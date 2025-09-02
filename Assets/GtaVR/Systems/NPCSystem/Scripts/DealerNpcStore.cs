using System;
using System.Collections.Generic;
using Core.Networking;
using Core.Systems.CosmeticSystem;
using UnityEngine;
using TradeSystem;

public class DealerNpcStore : BaseNPCStore
{
    [Header("Seller Store Dependencies")]   
    public List<DisplayItem> displayItems;
    
    [SerializeField] 
    private StoreData _storeData;

    protected DealerNPCBehaviour _sellerNpcBehaviour;
    
    public override void Spawned()
    {
        base.Spawned();
        if (npcBehaviour == null)
            Debug.LogError($"NPCBehaviour not assigned on {gameObject.name}");

        if (npcBehaviour is DealerNPCBehaviour sellerNpcBehaviour)
        {
            _sellerNpcBehaviour = sellerNpcBehaviour;
        }
        else
        {
            Debug.LogError($"NPCBehaviour assigned on {gameObject.name} is not a SellerNPCBheaviour");
        }
        
        SpawnItems();
    }
    
    private void SpawnItems()
    {
        if (_storeData.tradableData.Count > displayItems.Count)
        {
            Debug.LogError($"DealerNPCStore on {name}: Can't spawn all items because there are more items than display slots.");
        }
        
        int count = Math.Min(_storeData.tradableData.Count, displayItems.Count);
        for (int i = 0; i < count; i++)
        {
            var tradableData = _storeData.tradableData[i];
            var displayItem = displayItems[i];
            SpawnItem(tradableData, displayItem);
        }
    }

    private void SpawnItem(TradableData tradableData, DisplayItem displayItem)
    {
        displayItem.PriceText.text = $"{tradableData.buyCost}$";

        var item = Instantiate(tradableData.sellerPrefab, displayItem.DisplayPoint);
        if (item.TryGetComponent(out StoreInteractable storeInteractable))
        {
            storeInteractable.store = this;
        }
    }
    
    protected override void ProcessInteraction(HardwareHand hand, StoreInteractor storeInteractor, StoreInteractable storeInteractable)
    {
        if (hand.handCommand.gripAxisCommand < 0.5f)
            return;
        
        if (playerEconomyService == null)
        {
            Debug.LogWarning("Player economy service not found.");
            return;
        }
        
        BeginInteraction();

        if (playerEconomyService.GetCurrentMoney() < storeInteractable.itemData.buyCost)
        {
            npcBehaviour.PlayNegativeFeedback(Runner.LocalPlayer);
        }
        else
        {
            playerEconomyService.DeductMoney(storeInteractable.itemData.buyCost);
            if (storeInteractable.itemData.prefab != null)
            {
                Runner.Spawn(storeInteractable.itemData.prefab, storeInteractable.transform.position, storeInteractable.transform.rotation);
            }
        
            npcBehaviour.PlayPositiveFeedback(Runner.LocalPlayer);
        }

        StartCoroutine(ResetInteractionState());
    }

    protected override void OnResetInteraction()
    {
        base.OnResetInteraction();
        _sellerNpcBehaviour?.ShowSellContainer();
    }
}