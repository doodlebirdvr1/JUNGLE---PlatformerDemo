using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Interactions;
using Core.Networking;
using Core.Systems.CosmeticSystem;


namespace Cosmetic
{
    public class CosmeticInteractor : PersistentDetectionHandler<CosmeticInteractable>
    {
        [field: SerializeField]
        public Grabber grabber { get; private set; }
        [field: SerializeField]
        public NetworkHand networkHand { get; private set; }

        public NetworkedCosmeticData NetworkedCosmeticData;


        protected override void Start()
        {
            base.Start();
            OnDetected += OnCosmeticDetected;
            OnEntered += OnInteractionEntered;
            OnExited += OnInteractionExited;
        }

        private void OnDestroy()
        {
            OnDetected -= OnCosmeticDetected;
            OnEntered -= OnInteractionEntered;
            OnExited -= OnInteractionExited;
        }

        private void OnCosmeticDetected(CosmeticInteractable cosmeticInteractable)
        {
            cosmeticInteractable.Interact(this);

        }


        void OnInteractionEntered(CosmeticInteractable cosmeticInteractable)
        {
        }

        void OnInteractionExited(CosmeticInteractable cosmeticInteractable)
        {
            
        }
    }
}

