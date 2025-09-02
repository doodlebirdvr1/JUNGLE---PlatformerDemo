using Interactions;
using Core.Networking;
using UnityEngine;

namespace TradeSystem
{
    public class StoreInteractor : DetectionHandler<StoreInteractable>
    {
        [field: SerializeField]
        public Grabber grabber { get; private set; }
        [field: SerializeField]
        public NetworkHand networkHand { get; private set; }

        protected override void Start()
        {
            base.Start();
            OnDetected += OnStoreDetected;
        }

        private void OnDestroy()
        {
            OnDetected -= OnStoreDetected;
        }

        private void OnStoreDetected(StoreInteractable storeInteractable)
        {
            if(storeInteractable != null)
                storeInteractable.Interact(this);
        }
    }
}