using Interactions;
using Liv.Lck.Tablet;
using System.Collections;
using System.Collections.Generic;
using Core.Systems.ButtonInteraction;
using UnityEngine;

public class LCKButtonInteractable : ButtonInteractable
{

    [SerializeField] private LckButtonType buttonType;
    private LCKCameraController _cameraController;

    public enum LckButtonType
    {
        ToggleRecording,
        SelfieFlip,
        ThirdPersonPosition,
        ToggleOrientation,
        ToggleMicrophone,
        ToggleGameAudio
    }

    protected override void Start()
    {
        base.Start();
        _cameraController = FindObjectOfType<LCKCameraController>();
        if (_cameraController == null)
        {
            Debug.LogError("[LckButtonInteractable] LCKCameraController not found!");
        }
    }

    public override void Interact(ButtonInteractor interactor)
    {
        if (_cameraController == null) return;

        // Call base for visual/audio feedback
        base.Interact(interactor);

        // Handle LCK camera controls
        switch (buttonType)
        {
            case LckButtonType.ToggleRecording:
                _cameraController.ToggleRecording();
                break;
            case LckButtonType.SelfieFlip:
                _cameraController.ProcessSelfieFlip();
                break;
            case LckButtonType.ThirdPersonPosition:
                _cameraController.ProcessThirdPersonPosition();
                break;
            case LckButtonType.ToggleOrientation:
                _cameraController.ToggleOrientation();
                break;
            case LckButtonType.ToggleMicrophone:
                _cameraController.ToggleMicrophoneRecording(true);
                break;
            case LckButtonType.ToggleGameAudio:
                _cameraController.ToggleGameAudio();
                break;
        }
    }

    public override bool IsValid()
    {
        return base.IsValid() && _cameraController != null;
    }

    
}
