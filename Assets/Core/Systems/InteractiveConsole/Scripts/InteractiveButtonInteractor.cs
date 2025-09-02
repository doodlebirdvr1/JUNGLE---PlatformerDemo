using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveButtonInteractor : MonoBehaviour
{
    [SerializeField]
    private PersistentDetectionHandler<InteractiveButton> _interactionHandler;
    
    public void Initialize()
    {
        _interactionHandler.SetAutoDetection(true);
    }

    public void Dispose()
    {
        _interactionHandler.SetAutoDetection(false);
    }

    // Start is called before the first frame update
    public void Start()
    {
        _interactionHandler.OnEntered += PersistentDetectionHandler_OnEntered;
        _interactionHandler.OnExited += PersistentDetectionHandler_Exit;

    }

    private void OnDestroy()
    {
        _interactionHandler.OnEntered -= PersistentDetectionHandler_OnEntered;
        _interactionHandler.OnExited -= PersistentDetectionHandler_Exit;
    }

    private void PersistentDetectionHandler_OnEntered(InteractiveButton interactiveButton)
    {
        interactiveButton.Press(this);
    }

    private void PersistentDetectionHandler_Exit(InteractiveButton interactiveButton)
    {
        interactiveButton.Release(this);
    }
}
