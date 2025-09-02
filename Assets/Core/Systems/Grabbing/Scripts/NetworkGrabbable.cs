using System.Collections.Generic;
using Core.Networking;
using Fusion;
using UnityEngine;
using UnityEngine.Serialization;

namespace Interactions
{
    //Risk of bad re-sim, needs to tested further
    [DefaultExecutionOrder(NetworkRig.EXECUTION_ORDER + 1)]
    public class NetworkGrabbable : BasicGrabbable, IGrabbable
    {
        [Header("Network Grabbable")]
        [SerializeField]
        private NetworkGrabData _grabData;
        [field: SerializeField]
        public NetworkObject NetworkObject { get; private set; }

        public override IGrabData grabData => _grabData;

        /// <summary>
        /// Callback that happens on grab
        /// </summary>
        public override event GrabHandler OnGrabbed;

        #region Unity

        protected void Start()
        {
            _grabData.OnDespawned += OnDespawn;
            _grabData.OnStateAuthorityChanged += OnStateAuthorityChanged;
        }

        protected override void OnDestroy()
        {
            if (grabData != null)
            {
                _grabData.OnDespawned -= OnDespawn;
                _grabData.OnStateAuthorityChanged -= OnStateAuthorityChanged;
            }
        }

        #endregion


        /// <summary>
        /// triggers the grab, allow setup for the grabbable in relation to it's grabber
        /// </summary>
        /// <param name="grabber">grabber</param>
        public override void Grab(IGrabber grabber)
        {
            this.grabber = grabber;

            UpdateVisualAnchor(grabber);

            if (_grabData.HasStateAuthority)
            {
                OnStateAuthorityChanged(_grabData);
            }
            else
            {
                NetworkObject.RequestStateAuthority();
            }
        }

        public void OnStateAuthorityChanged(NetworkGrabData grabData)
        {

            if (grabData.HasStateAuthority)
            {
                if (grabber != null)
                {
                    this.grabData.isGrabbed = true;
                    _rigidBody.isKinematic = true;
                    _collider.isTrigger = true;
                    OnGrabbed?.Invoke();
                }
            }
        }
    }
}