using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Characters;
using UnityEngine.Serialization;

namespace AI
{
    [CreateAssetMenu(fileName = nameof(AIData), menuName = nameof(Characters) + "/" + nameof(AI) + "/" + nameof(AIData))]
    public class AIData : CharacterData
    {
        [Tooltip("time between decision adjustments")]
        public float reactionTime;
        [Tooltip("time to wait for next destination")]
        public float destinationWaitTime;
        [Tooltip("how long a memory should remain before being cleared")]
        public float memoryLifetime;
        public float stoppingDistance;
        [Header("Aiming")]
        public float maxAimAngle;
        public float lineOfSight;
        [Header("Stagger")]
        public float staggerTime;
        [Header("Wanted")]
        public float wantedTime = 5;
        [Header("Death")] 
        public float respawnTime = 20;
        public float despawnTime = 10;
        public float healthBarDuration = 15;
        [Header("Teleport")]
        public float teleportTimeThreshold = 20f;
        public float teleportDistanceThreshold = 50f;
    }
}