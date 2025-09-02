
using UnityEngine;
namespace Interactions
{
    public abstract class SphereDetector<T> : Detector<T> where T : class, IDetectable
    {

        [SerializeField]
        [Min(0f)]
        private float _radius;
        private SphereDetection<T> _sphereDetection;

        protected override void Start()
        {
            base.Start();
            _sphereDetection = new SphereDetection<T>(_origin, _radius, _detectableslayerMask);
        }
        public override bool TryDetect(out T result)
        {
            return _sphereDetection.TryDetectTarget(out result);
        }
        protected virtual void OnDrawGizmosSelected()
        {
            if (_origin == null) return;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(_origin.position, _radius);
        }
    }


}