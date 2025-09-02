using UnityEngine;

namespace MayGame.Core.Locomotion
{
    public class PositionOverride : MonoBehaviour
    {
        public Transform target;
        public bool overrideX;
        public bool overrideY;
        public bool overrideZ;
        public Vector3 offset;

        void LateUpdate()
        {
            if (target != null)
            {
                Vector3 targetPosition = target.position;
                Vector3 sourcePosition = transform.position;
                Vector3 newPosition = new Vector3(
                    overrideX ? targetPosition.x : sourcePosition.x,
                    overrideY ? targetPosition.y : sourcePosition.y,
                    overrideZ ? targetPosition.z : sourcePosition.z
                );
                transform.position = newPosition + transform.TransformVector(offset);
            }
        }
    }
}
