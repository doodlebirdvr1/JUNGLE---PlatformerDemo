using Core.Networking;
using Fusion;
using Interactions;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using Tools.Physics;
using UnityEngine;

public class LocalGrabber : MonoBehaviour, IGrabber
{
    public PlayerControllable playerController;

    [SerializeField]
    [Tooltip("Time between detection checks")]
    private float _detectionFrequency = 0.1f;

    public HardwareHand hand;
    [field: SerializeField]
    public GrabAnchorID anchorID { get; private set; }
    [SerializeField]
    private Transform _center;
    [SerializeField]
    private DisplacementToVelocityConverter _displacementToVelocityConverter;
    [SerializeField]
    private DetectionHandler<IGrabbable> _detectionHandler;
    [SerializeField]
    private float _maxThrowSpeed = 15f;

    public IGrabbable grabbable;
    public Transform grabTransform => _center;

    public NetworkObject NetworkObject => throw new System.NotImplementedException();

    private Coroutine _tick;
    public delegate void GrabHandler(IGrabbable grabbable);

    /// <summary>
    /// Callback that happens on grab
    /// </summary>
    public event GrabHandler OnGrabbed;
    /// <summary>
    /// Callback that happens on release
    /// </summary>
    public event GrabHandler OnReleased;

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        enabled = true;
        //this can even bbe moved to only happen on input as "if you are not grabbing there's really no point checking
        if (_tick != null)
        {
            StopCoroutine(_tick);
        }
        _tick = StartCoroutine(Tick());
    }

    public void Disable()
    {
        if (_tick != null)
        {
            StopCoroutine(_tick);
            _tick = null;
        }

        Release();
    }
    /// <summary>
    /// Input for grabbing and releasing
    /// </summary>
    /// <returns></returns>
    private bool UpdateInput()
    {
        if (hand.isGrabbing)
        {
            return true;
        }
        else
        {
            Release();
            return false;
        }
    }

    private bool TryGrab(IGrabbable grabbable)
    {
        if (grabbable.CanInteract())
        {
            this.grabbable = grabbable;
            grabbable.Grab(this);
            OnGrabbed?.Invoke(grabbable);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Triggers the release of a grabbable
    /// </summary>
    public void Release()
    {
        if (grabbable != null)
        {
            OnReleased?.Invoke(grabbable);
            grabbable = null;
        }
    }

    /// <summary>
    /// Meant to tick at a frequency to checking every frame
    /// </summary>
    /// <returns></returns>
    private IEnumerator Tick()
    {
        while (true)
        {
            yield return new WaitForSeconds(_detectionFrequency);
            //if a grab action was triggered, check if there's a grabbable nearby
            if (UpdateInput() && this.grabbable == null && _detectionHandler.TryDetect(out IGrabbable grabbable))
            {
                TryGrab(grabbable);
            }
        }
    }
}
