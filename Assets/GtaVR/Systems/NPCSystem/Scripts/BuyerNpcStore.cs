using Core.Networking;
using UnityEngine;
using TradeSystem;

public class BuyerNpcStore : BaseNPCStore
{
    public override void Spawned()
    {
        base.Spawned();
        if (npcBehaviour == null)
            Debug.LogError($"NPCBehaviour not assigned on {gameObject.name}");
    }

    protected override void ProcessInteraction(HardwareHand hand, StoreInteractor storeInteractor, StoreInteractable storeInteractable)
    {
        if (hand.handCommand.triggerAxisCommand < 0.5f || storeInteractor.grabber.grabbable is not ISellable sellable)
            return;

        if (npcBehaviour is not BuyerNPCBehaviour buyerNpcBehaviour)
            return;
        
        DrugPreference drugPreference = buyerNpcBehaviour.buyerNPCData.GetDrugPreference(sellable.tradableData.tradableItemName);
        if(drugPreference == null)
            return;

        BeginInteraction();

        if (Random.value < drugPreference.buyChance)
        {
            playerEconomyService?.AddMoney(sellable.tradableData.sellCost);
            Runner.Despawn(sellable.NetworkObject);
            npcBehaviour.PlayPositiveFeedback(Runner.LocalPlayer);
        }
        else if (Random.value < drugPreference.callCopChance)
        {
            npcBehaviour.PlayNegativeFeedback(Runner.LocalPlayer);
        }
        else
        {
            npcBehaviour.PlayNeutralFeedback(Runner.LocalPlayer);
        }

        StartCoroutine(ResetInteractionState());
    }
}