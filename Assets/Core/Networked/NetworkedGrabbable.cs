using Fusion;
using UnityEngine.XR.Interaction.Toolkit;
using Core.Networking;

public class NetworkedGrabbable : NetworkBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _grabInteractable;
    private NetworkTransform _networkTransform;
    private NetworkObject _networkObject;
    public HardwareHand grabberHand;
    
    [Networked]
    private NetworkBool IsGrabbed { get; set; }
    
    [Networked]
    private NetworkId GrabbingPlayerRef { get; set; }

    private void Awake()
    {
        _grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        _networkTransform = GetComponent<NetworkTransform>();
        _networkObject = GetComponent<NetworkObject>();

        if (_grabInteractable != null)
        {
            _grabInteractable.selectEntered.AddListener(OnGrabbed);
            _grabInteractable.selectExited.AddListener(OnReleased);
        }
    }

    public override void Spawned()
    {
        if (_networkTransform == null)
            _networkTransform = GetComponent<NetworkTransform>();
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (!HasStateAuthority) return;

        //Assign grabber hand
        grabberHand = args.interactorObject.transform.GetComponent<HardwareHand>();


        var playerObject = args.interactorObject.transform.GetComponentInParent<NetworkObject>();
        if (playerObject != null)
        {
            IsGrabbed = true;
            GrabbingPlayerRef = playerObject.Id;
            
            // Give control to the player who grabbed it
            Object.RequestStateAuthority();


           
        }
    }

    public void DestroyProduct()
    {
        Runner.Despawn(_networkObject);
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (!HasStateAuthority) return;

        IsGrabbed = false;
        GrabbingPlayerRef = default(NetworkId);
        
        // Return control to the server/host
        Object.AssignInputAuthority(Object.StateAuthority);
    }

    public override void FixedUpdateNetwork()
    {
        if (IsGrabbed)
        {
            // NetworkTransform will handle the position and rotation synchronization automatically
            // No need to manually update the transform
        }
    }
} 