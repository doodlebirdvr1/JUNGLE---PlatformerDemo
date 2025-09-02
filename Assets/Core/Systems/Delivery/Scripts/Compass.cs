using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DeliverySystem
{
    public class Compass : MonoBehaviour
    {
        [SerializeField]
        private Transform _visuals;

        private Transform _target;

        public void SetTarget(ICompassTarget target)
        {
            _target = target.transform;
            _visuals.gameObject.SetActive(true);
        }

        public void Clear()
        {
            _target = null;
            _visuals.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (_target != null)
            {
                UpdateDirection(_target.position);
            }
        }

        private void UpdateDirection(Vector3 direction)
        {
            _visuals.LookAt(direction);
        }

    }
}