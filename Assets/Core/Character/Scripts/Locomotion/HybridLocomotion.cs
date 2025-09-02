using System;
using System.Collections;
using System.Threading;
using Core.Locomotion;
using Core.Networking;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Scripts.Core.Locomotion
{
    public class HybridLocomotion : MonoBehaviour
    {
        [Header("References")] [SerializeField]
        private HardwareRig hardwareRig;
        [SerializeField] private Player player;
        [SerializeField] private HybridLocomotionSettings settings;
    
        private float originalMoveSpeed;
        private float originalTurnSpeed;
        private float originalKeyboardSpeed;
        private bool isSpeedModified = false;

        private CoreInputActions inputActions;
        private Vector2 leftStickInput;
        private Vector2 rightStickInput;
        private Vector2 keyboardInput;
        private bool isJumping;
        private Vector3 currentMoveDirection;
        private Rigidbody playerRigidbody;
        private CancellationTokenSource jumpCancellationSource;
        private bool jumpRequested;
        private float currentTurnAmount;
        private float editorTurnInput;
        private bool isDisposed = false;
        private float jumpCooldownTimer = 0f;

        private void Awake()
        {
            if (settings == null)
            {
                Debug.LogError("HybridLocomotion: Settings not assigned!");
                return;
            }

            if (hardwareRig == null)
                hardwareRig = GetComponentInParent<HardwareRig>();

            if (player == null)
                player = GetComponentInParent<Player>();

            playerRigidbody = player.GetComponent<Rigidbody>();
            if (playerRigidbody == null)
            {
                Debug.LogError("Player Rigidbody not found!");
            }

            // Initialize input actions
            inputActions = new CoreInputActions();
            originalMoveSpeed = settings.moveSpeed;
            originalTurnSpeed = settings.turnSpeed;
            originalKeyboardSpeed = settings.keyboardTurnSpeed;
        }

        /// <summary>
        /// Modifies the player's movement speed
        /// </summary>
        /// <param name="multiplier">How much to slow down the movement (higher = slower)</param>
        /// <param name="duration">How long the effect should last in seconds</param>
        public void ModifyMovementSpeed(float multiplier, float duration)
        {
            if (!isSpeedModified)
            {
                StartCoroutine(SpeedModificationCoroutine(multiplier, duration));
            }
        }

        private IEnumerator SpeedModificationCoroutine(float multiplier, float duration)
        {
            isSpeedModified = true;
            settings.moveSpeed = originalMoveSpeed * multiplier;
            settings.turnSpeed = originalTurnSpeed * multiplier;
            settings.keyboardTurnSpeed = originalKeyboardSpeed * multiplier;

            yield return new WaitForSeconds(duration);

            settings.moveSpeed = originalMoveSpeed;
            settings.turnSpeed = originalTurnSpeed;
            settings.keyboardTurnSpeed = originalKeyboardSpeed;
            isSpeedModified = false;
        }

        private void OnEnable()
        {
            inputActions.Enable();
            inputActions.LocomotionActionMap.LeftStickValue.performed += OnLeftStickPerformed;
            inputActions.LocomotionActionMap.LeftStickValue.canceled += OnLeftStickCanceled;
            inputActions.LocomotionActionMap.RightStickValue.performed += OnRightStickPerformed;
            inputActions.LocomotionActionMap.RightStickValue.canceled += OnRightStickCanceled;
            inputActions.LocomotionActionMap.Jump.performed += OnJumpPerformed;
            inputActions.LocomotionActionMap.Jump.canceled += OnJumpCanceled;

            // Keyboard movement
            inputActions.LocomotionActionMap.KeyboardMovement.performed += OnKeyboardMovementPerformed;
            inputActions.LocomotionActionMap.KeyboardMovement.canceled += OnKeyboardMovementCanceled;
            inputActions.LocomotionActionMap.KeyboardTurn.performed += OnKeyboardTurnPerformed;
            inputActions.LocomotionActionMap.KeyboardTurn.canceled += OnKeyboardTurnCanceled;
        }

        private void OnDisable()
        {
            inputActions.Disable();
            inputActions.LocomotionActionMap.LeftStickValue.performed -= OnLeftStickPerformed;
            inputActions.LocomotionActionMap.LeftStickValue.canceled -= OnLeftStickCanceled;
            inputActions.LocomotionActionMap.RightStickValue.performed -= OnRightStickPerformed;
            inputActions.LocomotionActionMap.RightStickValue.canceled -= OnRightStickCanceled;
            inputActions.LocomotionActionMap.Jump.performed -= OnJumpPerformed;
            inputActions.LocomotionActionMap.Jump.canceled -= OnJumpCanceled;

            // Keyboard movement
            inputActions.LocomotionActionMap.KeyboardMovement.performed -= OnKeyboardMovementPerformed;
            inputActions.LocomotionActionMap.KeyboardMovement.canceled -= OnKeyboardMovementCanceled;
            inputActions.LocomotionActionMap.KeyboardTurn.performed -= OnKeyboardTurnPerformed;
            inputActions.LocomotionActionMap.KeyboardTurn.canceled -= OnKeyboardTurnCanceled;

            // Reset jump state when disabled
            ResetJumpState();
        }

        private void OnDestroy()
        {
            isDisposed = true;
            CleanupJumpCancellationSource();
        }

        private void CleanupJumpCancellationSource()
        {
            if (jumpCancellationSource != null)
            {
                try
                {
                    if (!jumpCancellationSource.IsCancellationRequested)
                    {
                        jumpCancellationSource.Cancel();
                    }

                    jumpCancellationSource.Dispose();
                }
                catch (ObjectDisposedException)
                {
                    // Ignore if already disposed
                }
                finally
                {
                    jumpCancellationSource = null;
                }
            }
        }

        private void ResetJumpState()
        {
            isJumping = false;
            jumpRequested = false;
            CleanupJumpCancellationSource();
        }
        private void Update()
        {
            if (hardwareRig == null || hardwareRig.headset == null)
            {
                Debug.LogWarning("HybridLocomotion: HardwareRig or headset is null!");
                return;
            }

            // Update jump cooldown
            if (isJumping)
            {
                jumpCooldownTimer += Time.deltaTime;
                if (jumpCooldownTimer >= settings.jumpCooldown)
                {
                    // Only reset jump state if we're grounded
                    if (IsGrounded())
                    {
                        isJumping = false;
                        jumpCooldownTimer = 0f;
                    }
                }
            }

            // Handle continuous turning in editor using new input system
#if UNITY_EDITOR
            // Get the keyboard turn action value
            editorTurnInput = inputActions.LocomotionActionMap.KeyboardTurn.ReadValue<float>();
            if (Mathf.Abs(editorTurnInput) > 0.1f)
            {
                currentTurnAmount = editorTurnInput * settings.keyboardTurnSpeed * Time.deltaTime;
                currentTurnAmount = Mathf.Lerp(0, currentTurnAmount, Time.deltaTime * settings.turnSmoothing);
            }
            else
            {
                currentTurnAmount = 0f;
            }
#endif

            // Calculate movement direction from input
            Vector2 movementInput = leftStickInput.magnitude > 0.1f ? leftStickInput : keyboardInput;

            if (movementInput.magnitude > 0.1f && !settings.disableMovement)
            {
                // Calculate movement direction based on headset orientation
                Vector3 forward = hardwareRig.headset.transform.forward;
                Vector3 right = hardwareRig.headset.transform.right;

                // Remove vertical component
                forward.y = 0;
                right.y = 0;
                forward.Normalize();
                right.Normalize();

                currentMoveDirection = forward * movementInput.y + right * movementInput.x;
                currentMoveDirection.y = 0;
                currentMoveDirection.Normalize();
            }
            else
            {
                currentMoveDirection = Vector3.zero;
            }

            // Calculate VR turning amount
            if (Mathf.Abs(rightStickInput.x) > 0.1f)
            {
                currentTurnAmount = rightStickInput.x * settings.turnSpeed * Time.deltaTime;
                currentTurnAmount = Mathf.Lerp(0, currentTurnAmount, Time.deltaTime * settings.turnSmoothing);
            }
            else if (!UnityEngine.Application.isEditor)
            {
                currentTurnAmount = 0f;
            }
        }

        private void FixedUpdate()
        {
            if (playerRigidbody == null)
            {
                Debug.LogWarning("HybridLocomotion: PlayerRigidbody is null!");
                return;
            }

            // Apply movement through Rigidbody
            if (currentMoveDirection != Vector3.zero && !settings.disableMovement)
            {
                Vector3 targetVelocity = currentMoveDirection * settings.moveSpeed;
                Vector3 currentVelocity = playerRigidbody.linearVelocity;
                currentVelocity.y = 0; // Preserve vertical velocity

                // Smoothly interpolate to target velocity
                Vector3 newVelocity = Vector3.Lerp(currentVelocity, targetVelocity, Time.fixedDeltaTime * 10f);
                newVelocity.y = playerRigidbody.linearVelocity.y; // Restore vertical velocity

                // Apply the new velocity
                playerRigidbody.linearVelocity = newVelocity;

            }

            // Execute turning
            if (Mathf.Abs(currentTurnAmount) > 0.001f)
            {
                player.Turn(currentTurnAmount);
            }
        }

        private void OnLeftStickPerformed(InputAction.CallbackContext context)
        {
            leftStickInput = context.ReadValue<Vector2>();
        }

        private void OnLeftStickCanceled(InputAction.CallbackContext context)
        {
            leftStickInput = Vector2.zero;
        }

        private void OnRightStickPerformed(InputAction.CallbackContext context)
        {
            rightStickInput = context.ReadValue<Vector2>();
        }

        private void OnRightStickCanceled(InputAction.CallbackContext context)
        {
            rightStickInput = Vector2.zero;
        }

        private void OnKeyboardMovementPerformed(InputAction.CallbackContext context)
        {
            keyboardInput = context.ReadValue<Vector2>();
        }

        private void OnKeyboardMovementCanceled(InputAction.CallbackContext context)
        {
            keyboardInput = Vector2.zero;
        }

        private void OnKeyboardTurnPerformed(InputAction.CallbackContext context)
        {
            editorTurnInput = context.ReadValue<float>();
        }

        private void OnKeyboardTurnCanceled(InputAction.CallbackContext context)
        {
            editorTurnInput = 0f;
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            if (isDisposed) return;

            // Only allow jump if we're not jumping AND we're grounded
            if (!isJumping && IsGrounded())
            {
                isJumping = true;
                jumpCooldownTimer = 0f;
                if (player != null)
                {
                    player.Jump(settings.jumpForce);
                }
            }
        }

        private void OnJumpCanceled(InputAction.CallbackContext context)
        {
            if (isDisposed) return;
            // We don't need to do anything here as the cooldown handles the jump state
        }

        private bool IsGrounded()
        {
            if (playerRigidbody == null)
            {
                Debug.LogWarning("HybridLocomotion: PlayerRigidbody is null!");
                return false;
            }

            // Check if we're grounded using a raycast
            bool isGrounded = Physics.Raycast(playerRigidbody.position, Vector3.down, settings.groundCheckDistance);

            if (settings.showGroundCheck)
            {
                // Draw a ray in the Scene view
                Debug.DrawRay(playerRigidbody.position, Vector3.down * settings.groundCheckDistance,
                    isGrounded ? settings.groundCheckColor : settings.notGroundedColor, 0f, false);

                // Log ground check status
                Debug.Log(
                    $"Ground Check: {(isGrounded ? "Grounded" : "Not Grounded")} at distance {settings.groundCheckDistance}, Velocity Y: {playerRigidbody.linearVelocity.y}");
            }

            return isGrounded;
        }

        private void OnDrawGizmos()
        {
            if (!settings.showGroundCheck || playerRigidbody == null)
                return;

            bool isGrounded = Physics.Raycast(playerRigidbody.position, Vector3.down, settings.groundCheckDistance);
            Gizmos.color = isGrounded ? settings.groundCheckColor : settings.notGroundedColor;
            Gizmos.DrawLine(playerRigidbody.position,
                playerRigidbody.position + Vector3.down * settings.groundCheckDistance);
        }
    }
}