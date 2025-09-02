using Core.Systems.SceneManagement;
using Maintenance;
using PlayerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitializationSceneManager : MonoBehaviour
{
    [SerializeField]
    private VersionManager _versionManager;
    [SerializeField]
    private MaintenancePanel _maintenancePanel;

    // Start is called before the first frame update
    void Start()
    {
        if (_versionManager.state != VersionState.Pending)
        {
            ProccessVersion(_versionManager.state, _versionManager.message);
        }
        else
        {
            _versionManager.OnVersionConfirmed += ProccessVersion;
            _versionManager.OnVersionDeclined += ProccessVersion;

        }
    }

    private void OnDestroy()
    {
        _versionManager.OnVersionConfirmed -= ProccessVersion;
        _versionManager.OnVersionDeclined -= ProccessVersion;
    }

    private void ProccessVersion(VersionState state, string message)
    {
        switch (state)
        {
            case VersionState.Confirmed:
                {
                    OnVersionConfirmed();
                    break;
                }

            case VersionState.Unknown:
            case VersionState.Declined:
                {
                    OnVersionDeclined(message);
                    break;
                }
        }


    }

    private void OnVersionConfirmed()
    {
        LoadGameScene();
    }

    private void OnVersionDeclined(string message)
    {
        _maintenancePanel.SetMessage(message);
        _maintenancePanel.gameObject.SetActive(true);
    }

    private void LoadGameScene()
    {
        //Directly load the main scene
        // Get the SceneManagerService
        if (GameServiceManager.TryGetService<SceneManagerService>(out var sceneManager))
        {
            // Use the scene manager
            sceneManager.LoadGameScene();

            // Subscribe to events
            sceneManager.OnSceneLoadStarted += (sceneName) => Debug.Log($"Loading {sceneName}");
            sceneManager.OnSceneLoadCompleted += (sceneName) => Debug.Log($"Loaded {sceneName}");
            sceneManager.OnLoadingProgressUpdated += (progress) => Debug.Log($"Loading progress: {progress}");
        }
    }

}
