using UnityEngine;
using Fusion.Statistics;
using UnityEngine.InputSystem;

public class FusionStatsHandler : MonoBehaviour
{
    [SerializeField]
    private Transform _playerTransform;

    [Header("Reference to an existing world-space anchor")]
    public FusionStatsWorldAnchor statsAnchor;

    [Header("World space scale of the stats panel")]
    public float statsPanelScale = 0.0025f;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private CoreInputActions inputActions;
#endif

    private void OnEnable()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        inputActions = new CoreInputActions();
        inputActions.Enable();
        inputActions.LocomotionActionMap.LeftHandMenuButton.performed += OnLeftHandMenuButton;
#endif
    }

    private void OnDisable()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        inputActions.LocomotionActionMap.LeftHandMenuButton.performed -= OnLeftHandMenuButton;
        inputActions.Disable();
#endif
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private void OnLeftHandMenuButton(InputAction.CallbackContext obj)
    {
        ToggleStatsMenu();
    }
#endif

    private void ToggleStatsMenu()
    {
        if (FusionStatistics.Instance == null)
        {
            Debug.LogWarning("FusionStatistics instance not found.");
            return;
        }

        if (FusionStatistics.Instance.IsPanelActive)
        {
            FusionStatistics.Instance.DestroyStatisticsPanel();
            return;
        }

        if (statsAnchor == null)
        {
            Debug.LogError("No FusionStatsWorldAnchor assigned to FusionStatsHandler.");
            return;
        }

        if (_playerTransform == null)
        {
            Debug.LogError("Player Transform is not assigned.");
            return;
        }

        // Detach anchor from any parent
        statsAnchor.transform.parent = null;

        // Position anchor in front of the player's view
        Vector3 forward = _playerTransform.forward;
        Vector3 spawnPosition = _playerTransform.position + forward * 1.5f;
        statsAnchor.transform.position = spawnPosition;

        // Rotate the anchor to face the player
        Vector3 lookDirection = _playerTransform.position - spawnPosition;
        if (lookDirection.sqrMagnitude > 0.01f)
        {
            statsAnchor.transform.rotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
        }

        FusionStatistics.Instance.SetupStatisticsPanel();
        FusionStatistics.Instance.SetWorldAnchor(statsAnchor, statsPanelScale);
    }
}
