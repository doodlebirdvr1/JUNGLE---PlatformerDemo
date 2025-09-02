using Fusion;
using Interactions.Detectors;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.Weapons
{
    public class Projectile : NetworkBehaviour
    {
        [SerializeField]
        private PoliceTargetDetectionHandler _detectionHandler;
        [SerializeField]
        private SphereDetector _detector;
        [SerializeField]
        private Rigidbody _rigidBody;
        public Vector3 direction { get; protected set; }
        public float speed { get; protected set; }
        public float range { get; protected set; }
        public float duration { get; protected set; }
        public LayerMask layerMask { get; protected set; }

        private Vector3 _startPosition;
        private Coroutine _projectileMotion;

        public delegate void InitializeHandler();
        public delegate void OnDisposeHandler();

        public event InitializeHandler OnInitialized;
        public event OnDisposeHandler OnDispose;

        public void Launch()
        {
            if (_projectileMotion == null)
            {
                _projectileMotion = StartCoroutine(projectileTargetDetection());
                _rigidBody.linearVelocity = speed * direction;
            }
        }

        public void Initialize(Vector3 position, Vector3 direction, float speed, float range, float duration, LayerMask layerMask)
        {
            _startPosition = position;
            this.direction = direction.normalized;
            transform.position = position;
            transform.LookAt(transform.position + direction);
            this.speed = speed;
            this.range = range;
            this.duration = duration;
            _detector.interactionLayerMask = layerMask;
            Launch();
            gameObject.SetActive(true);
            OnInitialized?.Invoke();
        }

        private IEnumerator projectileTargetDetection()
        {
            while (Vector3.Distance(_startPosition, transform.position) < range)
            {
                yield return new WaitForEndOfFrame();

                if (_detectionHandler.TryDetect(out IPoliceTarget policeTarget))
                {
                    policeTarget.DisableControls(duration);
                    break;
                }

            }

            Disable();
        }


        private void Disable()
        {
            gameObject.SetActive(false);

            if (_projectileMotion != null)
            {
                StopCoroutine(_projectileMotion);
                _projectileMotion = null;
            }

            Runner.Despawn(Object);
            OnDispose?.Invoke();

        }
    }
}