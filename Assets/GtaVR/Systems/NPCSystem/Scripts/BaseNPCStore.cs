using System.Collections;
using Core.Networking;
using Fusion;
using TradeSystem;
using UnityEngine;

public abstract class BaseNPCStore : NetworkBehaviour
{
    [SerializeField]
    protected BaseNPCBehaviour npcBehaviour;

    protected float lastInteractionTime;
    protected PlayerEconomyService playerEconomyService;

    protected bool IsOnCooldown => Time.time - lastInteractionTime < npcBehaviour.npcData.interactionCooldown;

    public override void Spawned()
    {
        base.Spawned();
        if (!GameServiceManager.TryGetService(out playerEconomyService))
        {
            Debug.LogError("Player economy service not found.");
        }
    }

    public void Interact(StoreInteractor storeInteractor, StoreInteractable storeInteractable)
    {
        if (npcBehaviour.IsInteracting || IsOnCooldown)
        {
            npcBehaviour.PlayNeutralFeedback(Runner.LocalPlayer);
            lastInteractionTime = Time.time;
            return;
        }

        var hand = storeInteractor.networkHand.LocalHardwareHand;

        if (hand != null)
        {
            ProcessInteraction(hand, storeInteractor, storeInteractable);
        }
    }

    protected void BeginInteraction()
    {
        npcBehaviour.SetInteracting(true);
        lastInteractionTime = Time.time;
    }

    protected IEnumerator ResetInteractionState()
    {
        yield return new WaitForSeconds(npcBehaviour.npcData.interactionCooldown);
        npcBehaviour.SetInteracting(false);

        OnResetInteraction();
    }

    public virtual bool IsValid() => !IsOnCooldown && !npcBehaviour.IsInteracting;

    protected abstract void ProcessInteraction(HardwareHand hand, StoreInteractor storeInteractor,
        StoreInteractable storeInteractable);

    protected virtual void OnResetInteraction()
    {
        npcBehaviour.StartDialogue();
    }
}