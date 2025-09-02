using UnityEngine;

namespace Interactions
{
    public class SphereDetection<T> : IDetection<T> where T : class, IDetectable
    {
        private readonly float _radius;
        private readonly LayerMask _targetMask;
        private readonly Transform _origin;
        private readonly Collider[] _resultsBuffer;

        private readonly float _radiusSquared;

        public SphereDetection(Transform origin, float radius, LayerMask targetMask, int bufferSize = 10)
        {
            _origin = origin;
            _radius = radius;
            _targetMask = targetMask;
            _resultsBuffer = new Collider[bufferSize];

            _radiusSquared = radius * radius;
        }

        public bool TryDetectTarget(out T target)
        {
            int hitCount = Physics.OverlapSphereNonAlloc(_origin.position, _radius, _resultsBuffer, _targetMask);

            for (int i = 0; i < hitCount; i++)
            {
                GameObject go = _resultsBuffer[i].gameObject;
                T detectable = go.GetComponent<T>() ?? go.transform.parent?.GetComponent<T>();
                if (detectable == null || !detectable.IsValid()) continue;

                target = detectable;
                return true;
            }

            target = null;
            return false;
        }
    }
}
