using System.Collections;
using UnityEngine;
namespace Interactions
{
    public abstract class Detector<T> : MonoBehaviour where T : class, IDetectable
    {
        [SerializeField]
        protected Transform _origin;
        [SerializeField]
        protected LayerMask _detectableslayerMask;
        [SerializeField]
        private bool _continuousDetection;
        [Tooltip("in seconds")]
        [Min(0f)]
        [SerializeField]
        private float _detectionInterval;

        private Coroutine _tick = null;
        public delegate void DetectionEventHandler(T detectable);
        public event DetectionEventHandler OnDetected;
        protected virtual void Start()
        {
            SetAutoDetection(_continuousDetection);
        }

        public virtual void SetAutoDetection(bool isActive)
        {
            _continuousDetection = isActive;

            if (_continuousDetection && _tick == null)
            {
                _tick = StartCoroutine(Tick());
            }
            else if (_tick != null)
            {
                StopCoroutine(_tick);
                _tick = null;
            }
        }
        private IEnumerator Tick()
        {
            WaitForSeconds waitForSeconds = new WaitForSeconds(_detectionInterval);

            while (_continuousDetection)
            {
                yield return waitForSeconds;
                if (TryDetect(out T result))
                {
                    OnDetected?.Invoke(result);
                }
            }

            _tick = null;
        }

        public abstract bool TryDetect(out T result);


    }
}