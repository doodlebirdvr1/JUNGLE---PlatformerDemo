using UnityEngine;

namespace MyGame.Core.Locomotion
{
    public class RotationOverride : MonoBehaviour
    {
        public Transform target;
        public bool overrideX;
        public bool overrideY;
        public bool overrideZ;
        public bool useLocalRotation = true;

        void LateUpdate()
        {
            if (target != null)
            {
                if (useLocalRotation)
                {
                    Vector3 targetEuler = target.localRotation.eulerAngles;
                    Vector3 sourceEuler = transform.localRotation.eulerAngles;
                    Vector3 newEuler = new Vector3(
                        overrideX ? targetEuler.x : sourceEuler.x,
                        overrideY ? targetEuler.y : sourceEuler.y,
                        overrideZ ? targetEuler.z : sourceEuler.z
                    );
                    transform.localRotation = Quaternion.Euler(newEuler);
                }
                else
                {
                    Vector3 targetEuler = target.rotation.eulerAngles;
                    Vector3 sourceEuler = transform.rotation.eulerAngles;
                    Vector3 newEuler = new Vector3(
                        overrideX ? targetEuler.x : sourceEuler.x,
                        overrideY ? targetEuler.y : sourceEuler.y,
                        overrideZ ? targetEuler.z : sourceEuler.z
                    );
                    transform.rotation = Quaternion.Euler(newEuler);
                }
            }
        }
    }
}
