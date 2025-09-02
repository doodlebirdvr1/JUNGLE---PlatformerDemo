using Characters;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions.Detectors
{
    [CreateAssetMenu(fileName = nameof(LineOfSightData), menuName = nameof(Interactions) + "/" + nameof(LineOfSightData))]
    public class LineOfSightData : ScriptableObject
    {
        [SerializeField]
        public float range;
        [SerializeField]
        public int angle;
    }
}