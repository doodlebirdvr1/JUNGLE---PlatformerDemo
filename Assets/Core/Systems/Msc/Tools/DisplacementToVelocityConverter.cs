using System.Collections.Generic;
using UnityEngine;

namespace Tools.Physics
{
    /// <summary>
    /// Base setup to register displacement over a set of frames to calculate average direction and provide velocity
    /// </summary>
    public class DisplacementToVelocityConverter : MonoBehaviour
    {
        [SerializeField] [Tooltip("Transform of the object that we want to get the velocity from.")]
        public Transform targetTransform;
        [SerializeField] [Tooltip("Not needed. If there's a root transform from which the object moves from.")]
        private Transform _rootTransform;

        
        [Header("Sampling Settings")]
        [SerializeField] [Tooltip("Maximum sample size to calculate direction")]
        private int _sampleSize = 1;

        [SerializeField] [Tooltip("Ignore displacement samples smaller than this magnitude (helps reduce jitter)")]
        private float _minDisplacementThreshold = 0.01f;

        [Header("Throw Power")]
        [SerializeField] [Tooltip("Additional power multiplier, happens at the end of the direction average")]
        private float _powerMultiplier = 1f;

        [SerializeField]
        private float _throwingMagnitudeThreshold = 0.5f;

        [Header("Smoothing")]
        [SerializeField] [Range(0f, 1f)] private float _smoothingFactor = 0.8f;
        [SerializeField] [Range(0f, 1f)] private float _angularSmoothingFactor = 0.8f;

        private bool _isActive = false;
        private List<Vector3> _displacement = new List<Vector3>();
        private Vector3 _previousPosition = Vector3.zero;
        private Vector3 _previousRootPosition;
        private Quaternion _previousRotation = Quaternion.identity;

        private int _index = 0;
        private Vector3 _smoothedVelocity = Vector3.zero;
        private Vector3 _smoothedAngularVelocity = Vector3.zero;

        private void Awake()
        {
            if (targetTransform == null)
                targetTransform = transform;
        }
            
        /// <summary>
        /// Start registering displacement
        /// </summary>
        public void Activate()
        {
            _isActive = true;
            _index = 0;
            _previousPosition = targetTransform.position;
            _previousRotation = targetTransform.rotation;
            _previousRootPosition = _rootTransform == null ? Vector3.zero : _rootTransform.position;
            ResetDisplacement();
        }

        /// <summary>
        /// Stop registering displacements
        /// </summary>
        public void Disactivate()
        {
            _isActive = false;
        }

        void FixedUpdate()
        {
            RegisterDisplacement();
            RegisterAngularDisplacement();
        }

        /// <summary>
        /// Register displacement between previous position and current one
        /// </summary>
        public void RegisterDisplacement()
        {
            Vector3 worldDisplacement = targetTransform.position - _previousPosition;
            Vector3 rootDisplacement = _rootTransform == null ? Vector3.zero : _rootTransform.position - _previousRootPosition;

            Vector3 relativeDisplacement = worldDisplacement - rootDisplacement;
            Vector3 currentVelocity = relativeDisplacement / Time.deltaTime;
                
            if (_isActive && currentVelocity.magnitude > _minDisplacementThreshold)
            {
                _smoothedVelocity = Vector3.Lerp(_smoothedVelocity, currentVelocity, 1f - _smoothingFactor);
                if (_displacement.Count < _sampleSize)
                {
                    _displacement.Add(_smoothedVelocity);
                }
                else
                {
                    _displacement[_index % _sampleSize] = _smoothedVelocity;
                }

                _previousPosition = targetTransform.position;
                _previousRootPosition = _rootTransform == null ? Vector3.zero : _rootTransform.position;
                _index++;
            }
        }

        private void RegisterAngularDisplacement()
        {
            Quaternion deltaRotation = targetTransform.rotation * Quaternion.Inverse(_previousRotation);
            deltaRotation.ToAngleAxis(out float angle, out Vector3 axis);

            if (angle > 180f)
                angle -= 360f;

            var angularVelocity = axis * (angle * Mathf.Deg2Rad) / Time.deltaTime;
            _smoothedAngularVelocity = Vector3.Lerp(_smoothedAngularVelocity, angularVelocity, 1f - _angularSmoothingFactor);

            _previousRotation = targetTransform.rotation;
        }

        /// <summary>
        /// Get the end velocity based on average displacements and power multiplier
        /// </summary>
        public Vector3 GetVelocity()
        {
            if (_displacement.Count == 0)
                return Vector3.zero;

            Vector3 averageDisplacement = Vector3.zero;
            foreach (Vector3 d in _displacement)
            {
                averageDisplacement += d;
            }

            averageDisplacement /= _displacement.Count;

            if (averageDisplacement.magnitude >= _throwingMagnitudeThreshold)
            {
                averageDisplacement *= _powerMultiplier;
            }

            return averageDisplacement;
        }

        public Vector3 GetAngularVelocity()
        {
            return _smoothedAngularVelocity;
        }

        private void ResetDisplacement()
        {
            _displacement.Clear();
            _smoothedVelocity = Vector3.zero;
            _smoothedAngularVelocity = Vector3.zero;
        }
    }
}
