using Fusion;
using GtaVR.Scripts.Utility;
using Interactions;
using UnityEngine;

public class MoneyStash : NetworkBehaviour, IInteractable
{
    private static readonly int Opened = Animator.StringToHash("IsOpened");

    [Networked, OnChangedRender(nameof(OnOpenedChanged))]
    private bool IsOpened { get; set; }

    [SerializeField] 
    private Animator _animator;
    [SerializeField] 
    private Transform _moneySpawnPoint;
    [SerializeField] 
    private Collider _chestCollider;

    // VFX/SFX references
    [SerializeField] 
    private ParticleSystem _openVFX;
    [SerializeField] 
    private AudioSource _openSFX;

    [SerializeField]
    private MoneyStashData _moneyStashData;

    public override void Spawned()
    {
        // Ensure correct visual state for late joiners
        _animator.SetBool(Opened, IsOpened);

        if (IsOpened && _chestCollider != null)
            _chestCollider.enabled = false;
    }

    //Called on Open Animation of the MoneyStash
    private void SpawnMoney()
    {
        if (!HasStateAuthority)
            return;
        
        if (_moneyStashData.moneyPrefab != null)
        {
            for (int i = 0; i < _moneyStashData.nbMoneyToSpawn; i++)
            {
                var instance = Runner.Spawn(_moneyStashData.moneyPrefab, _moneySpawnPoint.position, Quaternion.identity);
                TweenUtility.PopOut(instance.transform, _moneySpawnPoint.position);
                if (instance.TryGetComponent<MoneyPickupItem>(out var moneyPickup))
                {
                    moneyPickup.SetValue(_moneyStashData.GetRandomMoneyValue());
                }
            }
        }
    }
    
    private void OnOpenedChanged()
    {
        _animator.SetBool(Opened, IsOpened);

        if (_chestCollider != null)
            _chestCollider.enabled = false;

        if (_openVFX != null)
            _openVFX.Play();

        if (_openSFX != null)
            _openSFX.Play();
    }

    public bool IsValid()
    {
        return !IsOpened;
    }

    public void Interact(GameObject go)
    {
        if (IsOpened)
            return;

        if (HasStateAuthority)
        {
            OpenStash();
        }
        else
        {
            RPC_OpenStash();
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_OpenStash()
    {
        if (!IsOpened)
        {
            OpenStash();
        }
    }

    private void OpenStash()
    {
        IsOpened = true;
    }
}