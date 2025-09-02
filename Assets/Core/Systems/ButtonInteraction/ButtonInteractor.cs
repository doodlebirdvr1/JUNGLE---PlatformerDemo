using Core.Networking;
using Interactions;
using UnityEngine;

namespace Core.Systems.ButtonInteraction
{
    public class ButtonInteractor : PersistentDetectionHandler<ButtonInteractable>
    {

        [field: SerializeField]
        public Grabber grabber { get; private set; }
        [field: SerializeField]
        public NetworkHand networkHand { get; private set; }



        protected override void Start()
        {
            base.Start();
            OnDetected += OnKeyDetected;

            OnEntered += OnKeyEntered;
            OnExited += OnKeyExited;
        }

        private void OnDestroy()
        {
            OnDetected -= OnKeyDetected;
            OnEntered -= OnKeyEntered;
            OnExited -= OnKeyExited;

        }

        private void OnKeyDetected(ButtonInteractable computerInteractable)
        {
        }

        private void OnKeyEntered(ButtonInteractable computerInteractable)
        {
            Debug.Log("OnKeyEntered");
            computerInteractable.Interact(this);

        }

        private void OnKeyExited(ButtonInteractable computerInteractable)
        {
            Debug.Log("OnKeyExited");

        }
        
        

    }
}
