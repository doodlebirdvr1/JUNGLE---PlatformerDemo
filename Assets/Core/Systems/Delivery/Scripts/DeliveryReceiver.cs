using Core.Networking;
using MissionSystem;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using TradeSystem;
using UnityEngine;
using WantedSystem;

namespace DeliverySystem
{
    public class DeliveryReceiver : BuyerNpcStore, IDeliveryReceiver, IMissionDestination
    {
        [SerializeField]
        private GameObject _selectionVisual;
        [SerializeField]
        private BuyerNPCBehaviour _behaviour;
        [SerializeField]
        private Effect _deliveryEffect;

        private void Awake()
        {
            if (GameServiceManager.TryGetService(out DeliveryService deliveryService, OnServiceReceived))
            {
                OnServiceReceived(deliveryService);
            }

            _behaviour.OnResponseChosen += OnResponseChosen;
        }

        private void OnDestroy()
        {
            if (GameServiceManager.TryGetService(out DeliveryService deliveryService))
            {
                deliveryService.Unregister(this);
            }

            _behaviour.OnResponseChosen -= OnResponseChosen;
        }

        protected override void ProcessInteraction(HardwareHand hand, StoreInteractor storeInteractor, StoreInteractable storeInteractable)
        {
            if (storeInteractor.grabber.grabbable is not ISellable sellable || !sellable.NetworkObject.TryGetComponent(out Deliverable deliverable) || deliverable.receiver != this)
            {
                return;
            }

            base.ProcessInteraction(hand, storeInteractor, storeInteractable);
        }

        public void OnServiceReceived(IService service)
        {
            if (service is DeliveryService deliveryService)
            {
                deliveryService.Register(this);
            }
        }

        public void Select(IDeliverable deliverable)
        {
            _selectionVisual.SetActive(true);
        }

        public void Deselect(IDeliverable deliverable)
        {
            _selectionVisual.SetActive(false);
        }

        private void OnResponseChosen(NPCResponseType responseType, PlayerRef player)
        {
            if (responseType == NPCResponseType.Positive)
            {
                _deliveryEffect.Initialize();
            }

            EndMission();
        }

        public void EndMission()
        {
            if (GameServiceManager.TryGetService(out DeliveryService deliveryService, OnServiceReceived))
            {
                deliveryService.EndMission();
            }
        }
    }
}