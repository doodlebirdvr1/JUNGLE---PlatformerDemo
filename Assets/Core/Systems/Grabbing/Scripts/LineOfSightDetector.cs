using System.Collections.Generic;
using Tools;
using UnityEngine;

namespace Interactions.Detectors
{
    public class LineOfSightDetector : Detector
    {
        [SerializeField]
        private LineOfSightData _lineOfSightData;
        [SerializeField]
        private Transform _center;
        [field: SerializeField]
        public LayerMask interactionLayerMask { get; private set; }
        [SerializeField]
        private Color _gizmoColor = Color.red;
        [SerializeField]
        private int _gizmoResolution = 10;

        public float range => _lineOfSightData.range;

        public override bool TryGetColliders(out Collider[] targets)
        {
            targets = Physics.OverlapSphere(_center.position, range, interactionLayerMask);
            List<Collider> targetsInSight = new List<Collider>();

            foreach (Collider collider in targets)
            {
                if (Helpers.HasLineOfSight(_center, collider.transform.position, _lineOfSightData.angle, range))
                {
                    if (Physics.Raycast(_center.position, (collider.transform.position - _center.position).normalized, out RaycastHit hit, range, interactionLayerMask))
                    {
                        Debug.DrawLine(_center.position, hit.transform.position, Color.green);
                        targetsInSight.Add(hit.collider);
                    }
                }
            }

            targets = targetsInSight.ToArray();
            return targets != null && targets.Length > 0;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = _gizmoColor;
            List<Vector3> points = new List<Vector3>();
            Shapes.GenerateSightCone(_center.position, _center.forward, _lineOfSightData.angle, _lineOfSightData.range, out points, _gizmoResolution);

            Vector3 prevPoint = points[0];
            Gizmos.DrawLine(_center.position, points[0]);
            for (int i = 1; i < points.Count; i++)
            {
                Gizmos.DrawLine(_center.position, points[i]);// Cone lines
                Gizmos.DrawLine(prevPoint, points[i]);// connect tips
                prevPoint = points[i];
            }
        }
    }
}