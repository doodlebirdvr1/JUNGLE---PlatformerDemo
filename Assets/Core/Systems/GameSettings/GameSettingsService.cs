using System.Collections;
using System.Collections.Generic;
using Core.Scripts.Core.Locomotion;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameSettingsService : MonoBehaviour, IService
{
    private CoreInputActions inputActions;
    private HybridLocomotion hybridLocomotion;

    private bool _hybridLocomotionEnabled;

    private void Awake()
    {
        // Initialize input actions
        inputActions = new CoreInputActions();

        // Get reference to HybridLocomotion component
        hybridLocomotion = FindObjectOfType<HybridLocomotion>();

        GameServiceManager.RegisterService(this);
        _hybridLocomotionEnabled = hybridLocomotion.enabled;
    }

    private void OnEnable()
    {
        // Enable the GameSettingsActionMap
        inputActions.GameSettingsActionMap.Enable();

        // Subscribe to the ToggleHybridLocomotion action
        inputActions.GameSettingsActionMap.ToggleHybridLocomotion.performed += OnToggleHybridLocomotion;
    }

    private void OnDisable()
    {
        // Unsubscribe from the action
        inputActions.GameSettingsActionMap.ToggleHybridLocomotion.performed -= OnToggleHybridLocomotion;

        // Disable the action map
        inputActions.GameSettingsActionMap.Disable();
    }

    private void OnToggleHybridLocomotion(InputAction.CallbackContext context)
    {
        _hybridLocomotionEnabled = !_hybridLocomotionEnabled;
        if (hybridLocomotion != null)
        {
            // Toggle the HybridLocomotion component
            hybridLocomotion.enabled = !hybridLocomotion.enabled;
        }
    }

    public void DisableHybridLocomotion()
    {
        hybridLocomotion.enabled = false;
    }
    public void EnableHybridLocomotion()
    {
        if (!_hybridLocomotionEnabled) return;
        hybridLocomotion.enabled = true;
    }

    private void OnDestroy()
    {
        // Clean up input actions
        inputActions.Dispose();

        GameServiceManager.UnregisterService(this);

    }



}
