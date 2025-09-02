using Locomotion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.Awareness
{
    [CreateAssetMenu(fileName = nameof(AwarenessData), menuName = nameof(AI) + "/" + nameof(Awareness) + "/" + nameof(AwarenessData))]
    public class AwarenessData : ScriptableObject
    {
        public AwarenessState state;
        public MovementSettings characterMovementSettings;
    }
}