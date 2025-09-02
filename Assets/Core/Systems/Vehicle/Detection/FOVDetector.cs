
using UnityEngine;
namespace Interactions
{
    public abstract class FOVDetector<T> : Detector<T> where T : class, IDetectable
    {
        [SerializeField]
        [Min(0.1f)]
        private float _radius;
        [SerializeField]
        [Range(0, 360)]
        private float _angle;
        private FOVDetection<T> _fovDetection;

        protected override void Start()
        {
            base.Start();
            _fovDetection = new FOVDetection<T>(_origin, _radius, _angle, _detectableslayerMask);
        }
        public override bool TryDetect(out T result)
        {
            return _fovDetection.TryDetectTarget(out result);
        }
    }
}