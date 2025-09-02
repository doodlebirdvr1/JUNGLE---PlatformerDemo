using System.Collections;
using Core.Systems.CosmeticSystem;
using DG.Tweening;
using Fusion;
using PlayerServices.Players;
using UnityEngine;

public class DealerNPCBehaviour : BaseNPCBehaviour
{
    private static readonly int ComeOver = Animator.StringToHash("ComeOver");

    public SellerNPCData sellerNpcData => npcData as SellerNPCData;

    [SerializeField]
    private DealerNpcStore _dealerNPCStore;

    [SerializeField]
    private float _minComeOverDelayInSeconds = 5f;
    [SerializeField]
    private float _maxComeOverDelayInSeconds = 20f;

    private Coroutine _idleAnimCoroutine;

    public override void Start()
    {
        base.Start();
        if (sellerNpcData == null)
        {
            Debug.LogError($"[{nameof(DealerNPCBehaviour)}] NPCData {nameof(npcData)} is not of type {nameof(SellerNPCData)}");
        }

        HideSellContainer();

        aiController.OnNearbyPlayerAdded += OnNearbyPlayerAdded;
        aiController.OnNearbyPlayerRemoved += OnNearbyPlayerRemoved;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        aiController.OnNearbyPlayerAdded -= OnNearbyPlayerAdded;
        aiController.OnNearbyPlayerRemoved -= OnNearbyPlayerRemoved;
    }

    protected override void OnClosePlayerAdded(PlayerController player)
    {
        base.OnClosePlayerAdded(player);

        ShowSellContainer();
    }

    protected override void OnClosePlayerRemoved(PlayerController player)
    {
        base.OnClosePlayerRemoved(player);
        if (!aiController.HasPlayersClose)
        {
            HideSellContainer();
        }
    }

    private void OnNearbyPlayerAdded(PlayerController player)
    {
        if (_idleAnimCoroutine == null)
        {
            _idleAnimCoroutine = StartCoroutine(PlayRandomTimedAnimation());
        }
    }

    private void OnNearbyPlayerRemoved(PlayerController player)
    {
        if (!aiController.HasPlayersClose && _idleAnimCoroutine != null)
        {
            StopCoroutine(_idleAnimCoroutine);
            _idleAnimCoroutine = null;
        }
    }

    public override void PlayPositiveFeedback(PlayerRef player)
    {
        base.PlayPositiveFeedback(player);
        HideSellContainer();
    }

    public void ShowSellContainer()
    {
        if (_dealerNPCStore != null)
        {
            foreach (DisplayItem displayItem in _dealerNPCStore.displayItems)
            {
                displayItem.Show();
            }
        }
    }

    public void HideSellContainer()
    {
        if (_dealerNPCStore != null)
        {
            foreach (DisplayItem displayItem in _dealerNPCStore.displayItems)
            {
                displayItem.Hide();
            }

        }
    }

    private IEnumerator PlayRandomTimedAnimation()
    {
        while (aiController.HasPlayersNearby)
        {
            if (animator != null)
            {
                animator.SetTrigger(ComeOver);
            }
            float waitTime = Random.Range(_minComeOverDelayInSeconds, _maxComeOverDelayInSeconds);
            yield return new WaitForSeconds(waitTime);
        }

        _idleAnimCoroutine = null;
    }
}
