using UnityEngine;

namespace Core.Locomotion
{
    [CreateAssetMenu(fileName = "HybridLocomotionSettings", menuName = "Core/Locomotion/Hybrid Locomotion Settings")]
    public class HybridLocomotionSettings : ScriptableObject
    {
        [Header("Movement Settings")]
        public float moveSpeed = 3f;
        public float jumpForce = 5f;
        public float turnSpeed = 100f;
        public float keyboardTurnSpeed = 120f;
        public float turnSmoothing = 10f;
        public bool disableMovement = true;

        [Header("Jump Settings")]
        public float groundCheckDistance = 0.1f;
        public float jumpCooldown = 0.3f;
        public bool showGroundCheck = true;
        public Color groundCheckColor = Color.green;
        public Color notGroundedColor = Color.red;

        [Header("Speed Control")]
        public float speedMultiplier = 1f;
    }
} 