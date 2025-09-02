using UnityEngine;

namespace Locomotion
{
    [CreateAssetMenu(fileName = "MovementSettings", menuName = "Locomotion/MovementSettings")]
    public class MovementSettings : ScriptableObject
    {
        public float maxSpeed;
        public float sharpness;
    }
}