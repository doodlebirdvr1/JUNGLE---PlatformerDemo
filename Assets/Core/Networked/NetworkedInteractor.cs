using UnityEngine;
using Fusion;
using UnityEngine.XR.Interaction.Toolkit;

public class NetworkedInteractor : NetworkBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor _interactor;
    private NetworkTransform _networkTransform;

    [Networked]
    private NetworkBool IsInteracting { get; set; }

    private void Awake()
    {
        _interactor = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();
        _networkTransform = GetComponent<NetworkTransform>();

        if (_interactor != null)
        {
            _interactor.selectEntered.AddListener(OnInteractionStarted);
            _interactor.selectExited.AddListener(OnInteractionEnded);
        }
    }

    public override void Spawned()
    {
        if (_networkTransform == null)
            _networkTransform = GetComponent<NetworkTransform>();
    }

    private void OnInteractionStarted(SelectEnterEventArgs args)
    {
        if (!HasStateAuthority) return;

        IsInteracting = true;
        
        // If the grabbed object has a NetworkedGrabbable component, it will handle the ownership
        var grabbable = args.interactableObject.transform.GetComponent<NetworkedGrabbable>();
        if (grabbable != null)
        {
            // The NetworkedGrabbable component will handle the ownership transfer
            Debug.Log($"Started interaction with {grabbable.gameObject.name}");
        }
    }

    private void OnInteractionEnded(SelectExitEventArgs args)
    {
        if (!HasStateAuthority) return;

        IsInteracting = false;
        
        var grabbable = args.interactableObject.transform.GetComponent<NetworkedGrabbable>();
        if (grabbable != null)
        {
            Debug.Log($"Ended interaction with {grabbable.gameObject.name}");
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (IsInteracting)
        {
            // Update network transform for hand/controller position
            //if (_networkTransform != null)
            //{
            //    _networkTransform..position = transform.position;
            //    _networkTransform.InterpolationTarget.rotation = transform.rotation;
            //}
        }
    }
} 