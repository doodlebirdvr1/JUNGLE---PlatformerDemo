using System.Collections.Generic;
using Core.Networking;
using Fusion;
using UnityEngine;
using UnityEngine.Serialization;

namespace Interactions
{
    //Risk of bad re-sim, needs to tested further
    [DefaultExecutionOrder(NetworkRig.EXECUTION_ORDER + 1)]
    public abstract class BasicGrabbable : MonoBehaviour, IGrabbable
    {
        [Header("Basic Grabbable")]
        [Header("Physics")]
        [SerializeField]
        protected Rigidbody _rigidBody;
        [SerializeField]
        protected Collider _collider;
        [field: SerializeField]
        protected bool isThrowable { get; set; } = true;
        public IGrabber grabber;
        public abstract IGrabData grabData { get; }
        [Header("Anchors")]
        [SerializeField]
        protected List<GrabAnchorData> _anchorData;

        public delegate void GrabHandler();
        /// <summary>
        /// Callback that happens on grab
        /// </summary>
        public virtual event GrabHandler OnGrabbed;
        /// <summary>
        /// Callback that happens on rellease
        /// </summary>
        public virtual event GrabHandler OnReleased;
        protected Transform selectedAnchor = null;

        #region Unity

        protected virtual void OnDestroy()
        {
            OnDespawn();
        }

        private void LateUpdate()
        {
            Follow();
        }

        #endregion

        public virtual bool CanInteract()
        {
            return grabData.isValid && !grabData.isGrabbed;
        }

        /// <summary>
        /// triggers the grab, allow setup for the grabbable in relation to it's grabber
        /// </summary>
        /// <param name="grabber">grabber</param>
        public virtual void Grab(IGrabber grabber)
        {
            this.grabber = grabber;

            UpdateVisualAnchor(grabber);
            grabData.isGrabbed = true;
            _rigidBody.isKinematic = true;
            _collider.isTrigger = true;
            OnGrabbed?.Invoke();
        }

        /// <summary>
        /// Make sure that the visual is anchored to the right parent whenever it's grabbed
        /// </summary>
        /// <param name="grabber">the grabbing object</param>
        public void UpdateVisualAnchor(IGrabber grabber)
        {
            GrabAnchorData anchorData = _anchorData.Find(anchors => anchors.anchorID == grabber.anchorID);

            if (anchorData != null)
            {
                selectedAnchor = anchorData.anchorTransform;
            }
        }



        public virtual void Follow()
        {
            if (grabber != null)
            {
                Vector3 localOffset = selectedAnchor.localPosition;
                Quaternion localRotation = selectedAnchor.localRotation;

                //Move grabbable for the anchor to aligns with the grabber's position
                transform.position = grabber.grabTransform.position - grabber.grabTransform.rotation * localOffset;
                //Rotate grabbable for theanchor matches the grabber's rotation
                transform.rotation = grabber.grabTransform.rotation * Quaternion.Inverse(localRotation);
            }
        }

        public void SetAnchor()
        {
            Vector3 grabberPos = grabber.grabTransform.position;
            Quaternion grabberRot = grabber.grabTransform.rotation;
            Quaternion grabbableRot = transform.rotation;

            Vector3 grabbablePos = transform.position;

            // Compute local offset of the anchor
            Vector3 localOffset = Quaternion.Inverse(grabberRot) * (grabberPos - grabbablePos);


            // Compute the local rotation of the anchor
            Quaternion localRotation = Quaternion.Inverse(grabbableRot) * grabberRot;
            selectedAnchor.SetLocalPositionAndRotation(localOffset, localRotation);

        }

        protected virtual void OnDespawn()
        {
            if (grabber != null)
            {
                grabber.Release();
            }
        }

        /// <summary>
        /// triggers the release of a grabbable making sure to detach it
        /// </summary>
        public virtual void Release(Vector3 velocity, Vector3 angularVelocity)
        {
            if (grabData.isValid)
            {
                grabData.isGrabbed = false;
            }

            //TODO: add a sperate IThrowable for throwing instead of it being part of grabbable
            if (isThrowable)
            {
                transform.position = grabber.grabTransform.position;
                transform.rotation = grabber.grabTransform.rotation;
                _rigidBody.isKinematic = false;
                _rigidBody.linearVelocity = velocity;
                _rigidBody.angularVelocity = angularVelocity;
            }

            _collider.isTrigger = false;

            grabber = null;

            OnReleased?.Invoke();
        }

        #region IDetectable

        public bool IsValid()
        {
            return CanInteract();
        }

        #endregion

    }
}