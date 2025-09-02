using UnityEngine;

namespace Core.Locomotion
{
    public class Surface : MonoBehaviour
    {
        [Range(0, 1)]
        public float slipPercentage;
    }
}
