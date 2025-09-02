using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions.Detectors
{
    public class SphereDetector : Detector
    {
        [SerializeField]
        private Transform _center;
        [SerializeField]
        protected float _radius;
        [field: SerializeField]
        public LayerMask interactionLayerMask { get; set; }
        [SerializeField]
        private Color _gizmoColor = Color.red;

        public override bool TryGetColliders(out Collider[] targets)
        {
            targets = Physics.OverlapSphere(_center.position, _radius, interactionLayerMask);
            return targets != null && targets.Length > 0;
        }


        #region Gizmos

        private void OnDrawGizmos()
        {
            if (_center != null)
            {
                Gizmos.color = _gizmoColor;
                Gizmos.DrawWireSphere(_center.position, _radius);
            }
        }

        #endregion
    }
}