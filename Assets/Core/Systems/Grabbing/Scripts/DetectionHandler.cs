using Fusion;
using Interactions;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Interactions
{
    /// <summary>
    /// meant to replace triggers and reduce performance cost while adding additional functionality 
    /// TODO:Add ENTER/STAY/EXIT events instead of just normal detection
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DetectionHandler<T> : MonoBehaviour where T : IDetectable
    {
        [SerializeField]
        protected Detector _detector;
        [Header("Auto detection")]
        [SerializeField]
        protected bool _autoDetect = false;
        [SerializeField]
        [Tooltip("Time between detection checks")]
        protected float _detectionFrequency;
        protected Coroutine _tick = null;

        public delegate void DetectionEventHandler(T detectable);
        public event DetectionEventHandler OnDetected;

        protected virtual void Start()
        {
            SetAutoDetection(_autoDetect);
        }

        public virtual void SetAutoDetection(bool isActive)
        {
            _autoDetect = isActive;

            if (_autoDetect && _tick == null)
            {
                _tick = StartCoroutine(Tick());
            }
            else if (!_autoDetect && _tick != null)
            {
                StopCoroutine(_tick);
                _tick = null;
            }

        }

        /// <summary>
        /// Detect any nearby detectable
        /// </summary>
        public virtual bool TryDetect(out T result)
        {
            result = default;
            if (_detector.TryGetColliders(out Collider[] colliders))
            {
                foreach (Collider hit in colliders)
                {
                    if (hit.transform.TryGetComponent(out T detectable) && Validate(detectable))
                    {
                        result = detectable;
                        OnDetected?.Invoke(result);
                        return true;
                    }
                }
            }

            return false;
        }


        /// <summary>
        /// Detect all nearby Detectables
        /// </summary>
        public virtual bool TryDetectAll(out List<T> results)
        {
            results = new List<T>();
         
            if (_detector.TryGetColliders(out Collider[] colliders))
            {
                foreach (Collider hit in colliders)
                {
                    if (hit.transform.TryGetComponent(out T detectable) && Validate(detectable))
                    {
                        results.Add(detectable);
                        OnDetected?.Invoke(detectable);
                    }
                }

                return results.Count > 0;
            }

            return false;
        }

        protected void Internal_OnDetected(T detectable)
        {
            OnDetected?.Invoke(detectable);
        }

        public virtual bool Validate(T detectable)
        {
            return detectable.IsValid();
        }

        /// <summary>
        /// Meant to tick at a frequency to checking every frame
        /// </summary>
        /// <returns></returns>
        protected virtual IEnumerator Tick()
        {
            //avoid garbage collection
            WaitForSeconds waitForSeconds = new WaitForSeconds(_detectionFrequency);

            while (_autoDetect)
            {
                yield return waitForSeconds;
                TryDetect(out T result);
            }

            _tick = null;
        }
    }
}