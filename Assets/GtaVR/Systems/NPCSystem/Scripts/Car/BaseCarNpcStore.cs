using Core.Networking;
using UnityEngine;
using TradeSystem;

public abstract class BaseCarNpcStore : DealerNpcStore
{
    [Header("Dependencies")]
    [SerializeField] private Transform _carSpawnPosition;
    [SerializeField] private CarSellerGarage _carSellerGarage;


    protected override void OnResetInteraction()
    {
        base.OnResetInteraction();
        _sellerNpcBehaviour?.ShowSellContainer();
    }

    public override bool IsValid()
    {
        return base.IsValid() && !_carSellerGarage.IsDoorOpen && CheckStock();
    }

    protected override void ProcessInteraction(HardwareHand hand, StoreInteractor storeInteractor,
    StoreInteractable storeInteractable)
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
            return;
        }

        playerEconomyService.DeductMoney(storeInteractable.itemData.buyCost);
        if (storeInteractable.itemData.prefab != null)
        {

            SpawnCar(storeInteractable);
            _carSellerGarage.RPC_ActivateGarage();

        }

        npcBehaviour.PlayPositiveFeedback(Runner.LocalPlayer);
    }


    protected virtual void SpawnCar(StoreInteractable storeInteractable)
    {
        GameObject car = Runner.Spawn(storeInteractable.itemData.prefab, _carSpawnPosition.position, Quaternion.identity).gameObject;

    }

    public abstract bool CheckStock();

}
