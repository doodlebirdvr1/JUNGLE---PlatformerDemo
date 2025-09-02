using Fusion;
using Core.Networking;
using System.Collections;
using Tools.Physics;
using UnityEngine;
using PlayerServices.Players;

namespace Interactions
{
    /// <summary>
    /// Basic grabber that interacts with objects of type <see cref="IGrabbable"/>
    /// </summary>
    public class Grabber : MonoBehaviour, IDetachableGrabber
    {
        public PlayerControllable playerController;

        [SerializeField]
        [Tooltip("Time between detection checks")]
        private float _detectionFrequency = 0.1f;

        public NetworkHand hand;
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
        public NetworkObject NetworkObject => hand.Object;
        public Vector3 physicalWorldPosition => hand.LocalHardwareHand.transform.position;
        public Vector3 physicalLocalPosition => hand.inputPosition;

        [field: SerializeField]
        public Transform attachment { get; private set; }
        [field: SerializeField]
        public float detachDistance { get; private set; } = 1;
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

        private Vector3 _initialVisualPosition = Vector3.zero;
        private Quaternion _initiialRotation = Quaternion.identity;

        private void Start()
        {
            Initialize();
            _initialVisualPosition = attachment.localPosition;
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
            if (hand.Object.HasStateAuthority && hand.LocalHardwareHand.isGrabbing)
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
                _displacementToVelocityConverter.Activate();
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
                var velocity = _displacementToVelocityConverter.GetVelocity();
                Vector3 releaseVelocity = Vector3.ClampMagnitude(velocity, _maxThrowSpeed);
                grabbable.Release(releaseVelocity, _displacementToVelocityConverter.GetAngularVelocity());
                _displacementToVelocityConverter.Disactivate();
                OnReleased?.Invoke(grabbable);
                grabbable = null;
                ResetAttachment();
            }
        }

        public void ResetAttachment()
        {
            attachment.localPosition = _initialVisualPosition;
            attachment.localRotation = _initiialRotation;
            hand.disableTracking = false;
        }

        public void DetachAttachment()
        {
            hand.disableTracking = true;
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
}