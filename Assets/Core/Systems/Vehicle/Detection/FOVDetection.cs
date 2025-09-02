using UnityEngine;

namespace Interactions
{
    public class FOVDetection<T> : IDetection<T> where T : class, IDetectable
    {
        private readonly float _radius;
        private readonly LayerMask _targetMask;
        private readonly Transform _origin;
        private readonly Collider[] _resultsBuffer;

        private readonly float _radiusSquared;
        private readonly float _halfAngleCos;

        public FOVDetection(Transform origin, float radius, float angle, LayerMask targetMask, int bufferSize = 10)
        {
            _origin = origin;
            _radius = radius;
            _targetMask = targetMask;
            _resultsBuffer = new Collider[bufferSize];

            _radiusSquared = radius * radius;
            _halfAngleCos = Mathf.Cos(angle * 0.5f * Mathf.Deg2Rad);
        }

        public bool TryDetectTarget(out T target)
        {
            int hitCount = Physics.OverlapSphereNonAlloc(_origin.position, _radius, _resultsBuffer, _targetMask);

            for (int i = 0; i < hitCount; i++)
            {
                GameObject go = _resultsBuffer[i].gameObject;
                T detectable = go.GetComponent<T>();
                if (detectable == null || !detectable.IsValid()) continue;

                Vector3 dirToTarget = go.transform.position - _origin.position;
                if (dirToTarget.sqrMagnitude > _radiusSquared) continue;

                float dot = Vector3.Dot(_origin.forward, dirToTarget.normalized);
                if (dot < _halfAngleCos) continue;

                target = detectable;
                return true;
            }

            target = null;
            return false;
        }
    }
}
