using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Interactions.Detectors
{
    public class BoxDetector : Detector
    {
        [SerializeField]
        private Transform _center;
        [SerializeField]
        protected Vector3 _extends;
        [field: SerializeField]
        public LayerMask interactionLayerMask { get; private set; }
        [SerializeField]
        private Color _gizmoColor = Color.red;

        public override bool TryGetColliders(out Collider[] targets)
        {
            targets = Physics.OverlapBox(_center.position, _extends / 2, _center.rotation, interactionLayerMask);
            return targets != null && targets.Length > 0;
        }


        #region Gizmos

        private void OnDrawGizmos()
        {
            if (_center != null)
            {
                Matrix4x4 originalMatrix = Gizmos.matrix;
                Gizmos.matrix = _center.localToWorldMatrix;
                Gizmos.color = _gizmoColor;
                Gizmos.DrawWireCube(Vector3.zero, _extends);
            }
        }

        #endregion
    }
}