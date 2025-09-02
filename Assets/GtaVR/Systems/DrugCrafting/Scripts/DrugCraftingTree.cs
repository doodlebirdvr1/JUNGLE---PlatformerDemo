using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Interactions;
using PlayerServices.Players;
using Property;
using System;

public class DrugCraftingTree : NetworkBehaviour, IInteractable, IPurchasable
{
    [Networked]
    private bool IsGrowing { get; set; }
    [Networked, OnChangedRender(nameof(OnDrugsReadyChanged))] 
    private bool DrugsReady { get; set; }
    [Networked] 
    private float GrowStartTime { get; set; }
    
    [SerializeField] 
    private Transform branches;
    [SerializeField] 
    private List<Transform> _anchors = new List<Transform>();

    [Header("Growth Settings")] 
    [SerializeField]
    private Vector3 _finalBranchesPosition;
    [SerializeField]
    private float _finalScale = 0.5f; 
    
    [Header("Purchasable Settings")]
    [SerializeField]
    private float price;
    
    public float Price => price;

    [HideInInspector]
    [Networked]
    public bool Bought { get; set; }
    
    private AnimationCurve _scaleCurve = new AnimationCurve();
    private Vector3 _startPosition;
    private DrugCraftingData _currentData;
    private readonly List<CraftedDrugInteractable> _spawnedDrugs = new();
    private readonly Dictionary<CraftedDrugInteractable, Transform> _drugTransforms = new();

    public event Action<float> OnPriceChange;

    public bool AreDrugsReady() => DrugsReady;

    private void Start()
    {
        _startPosition = branches.localPosition;
        _scaleCurve = GenerateLogarithmicCurve(_finalScale);
    }

    private AnimationCurve GenerateLogarithmicCurve(float maxValue = 0.5f, int resolution = 20)
    {
        AnimationCurve curve = new AnimationCurve();
        for (int i = 0; i <= resolution; i++)
        {
            float t = i / (float)resolution;
            float y = Mathf.Log10(1 + 9 * t);
            curve.AddKey(t, y * maxValue);
        }
        return curve;
    }

    private void StartGrowth(DrugCraftingData data)
    {
        _currentData = data;
        GrowStartTime = Runner.SimulationTime;
        IsGrowing = true;
        DrugsReady = false;
        
        SpawnDrugs();
    }
    
    public override void FixedUpdateNetwork()
    {
        base.FixedUpdateNetwork();
        if (HasStateAuthority && IsGrowing && _currentData != null)
        {
            float elapsed = Runner.SimulationTime - GrowStartTime;
            float t = Mathf.Clamp01(elapsed / _currentData.growTime);
            float halfTime = _currentData.growTime / 2f;

            AnimateGrowth(elapsed, halfTime);

            if (t >= 1f)
            {
                IsGrowing = false;
                DrugsReady = true;
                _drugTransforms.Clear();
            }
        }
    }

    private void AnimateGrowth(float elapsed, float halfTime)
    {
        if (elapsed <= halfTime)
        {
            // Phase 1: Animate branches position and scale
            float moveT = elapsed / halfTime;

            branches.localPosition = Vector3.Lerp(_startPosition, _finalBranchesPosition, moveT);
            branches.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, moveT);
        }
        else
        {
            // Phase 2: Animate drug growth
            float scaleT = (elapsed - halfTime) / halfTime;
            float curveValue = _scaleCurve.Evaluate(scaleT);

            foreach (var kvp in _drugTransforms)
            {
                var target = kvp.Key.transform;
                var anchor = kvp.Value;

                target.position = anchor.position;
                target.rotation = anchor.rotation;
                target.localScale = Vector3.one * curveValue;
            }
        }
    }
    
    //Prediction for clients
    private void Update()
    {
        if (!Runner || !Runner.IsRunning || HasStateAuthority || _currentData == null || !IsGrowing)
            return;

        float elapsed = Runner.SimulationTime - GrowStartTime;
        float halfTime = _currentData.growTime / 2f;
        AnimateGrowth(elapsed, halfTime);
    }
    
    private void SpawnDrugs()
    {
        if (!HasStateAuthority)
            return;

        for (int i = 0; i < _currentData.amountPerPrefab && i < _anchors.Count; i++)
        {
            var anchor = _anchors[i];
            
            var spawned = Runner.Spawn(
                _currentData.prefabToSpawn,
                anchor.position,
                anchor.rotation
            );

            spawned.transform.localScale = Vector3.zero;

            if (spawned.TryGetComponent<CraftedDrugInteractable>(out var drug))
            {
                drug.tree = this;
                _spawnedDrugs.Add(drug);
                _drugTransforms[drug] = anchor;
            }
        }
    }

    //Always ran from StateAuthority
    public void OnDrugHarvested(CraftedDrugInteractable drugInteractable)
    {
        if (!HasStateAuthority)
            return;
        
        if (!_spawnedDrugs.Contains(drugInteractable))
            return;

        if (drugInteractable.drugData.prefab != null)
        {
            Runner.Spawn(drugInteractable.drugData.prefab, drugInteractable.transform.position, Quaternion.identity);
        }

        Runner.Despawn(drugInteractable.networkObject);
        _spawnedDrugs.Remove(drugInteractable);

        if (_spawnedDrugs.Count == 0)
        {
            _currentData = null;
            DrugsReady = false;
        }
    }

    public bool IsValid() => !IsGrowing && _currentData == null;

    // Client
    public void Interact(GameObject obj)
    {
        if (!Bought)
            return;
        
        if (!obj.TryGetComponent<Grabber>(out var grabber))
            return;

        if (!IsValid())
            return;

        if (grabber.grabbable is not Seed seed)
            return;

        grabber.grabbable = null;
        
        //data is set in RPC for StateAuthority. We validate on StateAuthority and it needs to still be null.
        if (!HasStateAuthority)
        {
            _currentData = seed.drugData;
        }
        
        RPC_RequestPlant(seed.NetworkObject.Id);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestPlant(NetworkId seedId)
    {
        if (!IsValid())
        {
            return;
        }

        if (Runner.TryFindObject(seedId, out NetworkObject seedObj)
            && seedObj.TryGetComponent<Seed>(out var seed))
        {
            Runner.Despawn(seedObj);
            StartGrowth(seed.drugData);
            RPC_NotifySeedPlanted(seedId);
        }
    }
    
    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_NotifySeedPlanted(NetworkId seedId)
    {
        if (Runner.TryFindObject(seedId, out NetworkObject seedObj))
        {
            seedObj.gameObject.SetActive(false);
        }
    }

    private void OnDrugsReadyChanged()
    {
        //Reset when all drugs are harvested
        if (!DrugsReady)
        {
            _currentData = null;
            branches.localPosition = _startPosition;
            branches.localScale = Vector3.zero;
        }
    }

    public bool IsPurchasable()
    {
        return !Bought;
    }
    
    public void Purchase(PlayerRef playerRef, PlayerControllable playerControllable)
    {
        RPC_SetOwner();
    }
    
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_SetOwner()
    {
        Bought = true;
    }
}
