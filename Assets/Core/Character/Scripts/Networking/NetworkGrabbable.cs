using Fusion;
using UnityEngine.XR.Interaction.Toolkit;

namespace MyGame.Networking
{
    public class NetworkGrabbable : NetworkBehaviour
    {
        public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

        private bool IsLocalPlayer => Object != null && Object.HasStateAuthority;

        private void OnEnable()
        {
            grabInteractable.selectEntered.AddListener(OnSelectEnter);
            grabInteractable.selectExited.AddListener(OnSelectExit);
        }

        private void OnDisable()
        {
            grabInteractable.selectEntered.RemoveListener(OnSelectEnter);
            grabInteractable.selectExited.RemoveListener(OnSelectExit);
        }

        

        private void OnSelectExit(SelectExitEventArgs arg0)
        {
        }

        private void OnSelectEnter(SelectEnterEventArgs arg0)
        {
            if (Object != null && !IsLocalPlayer)
            {
                Object.RequestStateAuthority();
            }
        }
    }
}
