using Interactions;
using UnityEngine;

namespace TradeSystem
{
    public class StoreInteractable : MonoBehaviour, IDetectable
    {
        public BaseNPCStore store;
        public TradableData itemData;
        public void Interact(StoreInteractor storeInteractor)
        {
            store.Interact(storeInteractor, this);
        }

        public bool IsValid()
        {
            return store.IsValid();
        }
    }
}