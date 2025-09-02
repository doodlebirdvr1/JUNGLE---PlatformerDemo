using Fusion.XR.Shared.Grabbing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    public class StaticGrabbable : BasicGrabbable
    {
        [SerializeField]
        protected NetworkGrabData _grabData;
        public override IGrabData grabData => _grabData;
        public bool _snapOff = false;
        [SerializeField]
        private bool _isTrigger = false;

        protected Vector3 localOffset;
        protected Quaternion localRotation;
        protected Vector3 _initialPosition = Vector3.zero;

        public override event GrabHandler OnReleased;
        protected IDetachableGrabber detachableGrabber;

        public override void Grab(IGrabber grabber)
        {
            base.Grab(grabber);

            if (grabber is IDetachableGrabber detachableGrabber)
            {
                _initialPosition = transform.localPosition;
                this.detachableGrabber = detachableGrabber;
                detachableGrabber.DetachAttachment();
            }
        }

        public override void Follow()
        {
            if (detachableGrabber != null)
            {
                localOffset = selectedAnchor.localPosition;
                localRotation = selectedAnchor.localRotation;

                //move attached hand
                detachableGrabber.attachment.position = transform.position - grabber.grabTransform.rotation * localOffset;
                detachableGrabber.attachment.rotation = transform.rotation * Quaternion.Inverse(localRotation);
                CheckDetachDistance();
            }
        }

        public override void Release(Vector3 velocity, Vector3 angularVelocity)
        {
            if (grabData.isValid)
            {
                grabData.isGrabbed = false;
            }


            _collider.isTrigger = _isTrigger;
            if (grabber is Grabber handGrabber)
            {
                handGrabber.hand.disableTracking = false;
            }
            grabber = null;
            detachableGrabber = null;
            transform.localPosition = _initialPosition;
            OnReleased?.Invoke();
        }

        protected void CheckDetachDistance()
        {
            if (_snapOff && Vector3.Distance(detachableGrabber.attachment.position, detachableGrabber.physicalWorldPosition) >= detachableGrabber.detachDistance)
            {
                detachableGrabber.Release();
            }
        }
    }
}