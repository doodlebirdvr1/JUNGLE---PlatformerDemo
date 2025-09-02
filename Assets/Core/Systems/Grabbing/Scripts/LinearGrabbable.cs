using Core.Networking;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    [DefaultExecutionOrder(NetworkRig.EXECUTION_ORDER + 1)]
    public class LinearGrabbable : StaticGrabbable
    {

        [SerializeField]
        private Transform _minLocation;
        [SerializeField]
        private Transform _maxLocation;

        public Transform MinLocation => _minLocation;
        public Transform MaxLocation => _maxLocation;

        [SerializeField] private float smoothTime = 0.1f;

        private float _currentT = 0f;
        private float _velocityT = 0f;

        public event Action<float> OnFollow;
        public event Action<float> OnLinearGrabbableRelease;
        public override void Grab(IGrabber grabber)
        {
            base.Grab(grabber);
            _initialPosition = transform.localPosition;
        }

        public override void Follow()
        {
            if (detachableGrabber != null)
            {

                Vector3 pathDisplacement = _maxLocation.position - _minLocation.position;

                Vector3 handDisplacement = detachableGrabber.physicalWorldPosition - _minLocation.position;

                // Project handDisplacement onto path direction
                float projectedLength = Vector3.Dot(handDisplacement, pathDisplacement.normalized);
                float targetT = Mathf.Clamp01(projectedLength / pathDisplacement.magnitude);


                _currentT = Mathf.SmoothDamp(_currentT, targetT, ref _velocityT, smoothTime);

                transform.position = Vector3.Lerp(_minLocation.position, _maxLocation.position, _currentT);

                OnFollow?.Invoke(_currentT);

                base.Follow();
            }
        }
        public override void Release(Vector3 velocity, Vector3 angularVelocity)
        {
            base.Release(velocity, angularVelocity);
            OnLinearGrabbableRelease?.Invoke(_currentT);
            _currentT = 0;
            //transform.localPosition = _initialPosition;
        }

        public void EnalbeGrab()
        {
            _collider.enabled = true;
        }

        public void DisableGrab()
        {
            _collider.enabled = false;
            if (detachableGrabber != null) detachableGrabber.Release();
        }
    }

}