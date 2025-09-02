using System;
using Oculus.Platform;
using UnityEngine;
using UnityEngine.SceneManagement;
using Oculus.Platform.Models;
using Core.Systems.SceneManagement;
using Core.Systems.BuildSystem;

namespace Core.Systems.OculusServices
{
    public class OculusEntitlementCheck : MonoBehaviour, IService
    {
        public string userID;
        public string userName;
        public string aliasName;
        public string oculusNonce;
        public bool IsEntitled { get; private set; }

        [SerializeField] private GameObject loadingText;
        [SerializeField] private GameObject errorText;

        public bool quitAppOnNotEntitled = false;

        // The app can optionally subscribe to these events to do custom entitlement check logic.
        public event Action UserFailedEntitlementCheck;
        public event Action UserPassedEntitlementCheck;

        public delegate void LoginHandler(User user);
        public event LoginHandler OnLoginSuccess;

        private BuildConfigService buildConfigService;

        private void Awake()
        {
            if (quitAppOnNotEntitled)
            {
                UserFailedEntitlementCheck += QuitAppOnFailure;
            }

            GameServiceManager.RegisterService(this);
        }

        private void Start()
        {
            // Check if it's a store build
            if (GameServiceManager.TryGetService(out BuildConfigService buildConfigService, OnBuildServiceFound))
            {
                OnBuildServiceFound(buildConfigService);
            }
        }

        private void OnBuildServiceFound(IService service)
        {
            buildConfigService = (BuildConfigService)service;

            if (buildConfigService.IsStoreBuild())
            {
                //Running in Store Build mode
                PerformUserEntitlementCheck();
            }
            else if (buildConfigService.IsLocalBuild())
            {
                //Running in Local Build mode
                LoadGameScene();
            }


        }

        void LoadGameScene()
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

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }

        public void PerformUserEntitlementCheck()
        {
            // Init the Oculus Platform SDK and send an entitlement check request.
            if (!Oculus.Platform.Core.IsInitialized())
            {
                try
                {
                    Oculus.Platform.Core.AsyncInitialize().OnComplete(PlatformInitializeCallback);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Exception occurred during OvrPlatform init - {e.Message}");
                    UserFailedEntitlementCheck?.Invoke();
                }
            }
        }

        public void PlatformInitializeCallback(Message<PlatformInitialize> msg)
        {
            if (msg == null)
            {
                Debug.LogError("OvrPlatform init failed - null message received");
                UserFailedEntitlementCheck?.Invoke();
                return;
            }

            if (msg.IsError)
            {
                Debug.LogError($"OvrPlatform init resulted in failure. - {msg.GetError().Message}");
                UserFailedEntitlementCheck?.Invoke();
                return;
            }

            if (msg.Data == null)
            {
                Debug.LogError("OvrPlatform init failed - null data received");
                UserFailedEntitlementCheck?.Invoke();
                return;
            }

            if (msg.Data.Result != PlatformInitializeResult.Success)
            {
                Debug.LogError($"OvrPlatform init resulted in failure. - {msg.Data.Result}");
                UserFailedEntitlementCheck?.Invoke();
                return;
            }

            try
            {
                Entitlements.IsUserEntitledToApplication().OnComplete(EntitlementCheckCallback);
            }
            catch (Exception e)
            {
                Debug.LogError($"Exception occurred during Entitlement Check - {e.Message}");
                UserFailedEntitlementCheck?.Invoke();
            }
        }

        private void EntitlementCheckCallback(Message msg)
        {
            if (!msg.IsError)
            {
                Debug.Log("You are entitled to use this app.");
                GetLoggedInUser();
            }
            else
            {
                Debug.LogError("You are NOT entitled to use this app.");
                UserFailedEntitlementCheck?.Invoke();
            }
        }

        void GetLoggedInUser()
        {
            Oculus.Platform.Users.GetLoggedInUser().OnComplete(OnLoggedInUserCallback);
        }

        void OnLoggedInUserCallback(Message<User> msg)
        {
            if (msg.IsError)
            {
                Debug.LogErrorFormat("Oculus: Error getting logged in user. Error Message: {0}",
                    msg.GetError().Message);
                //VRUtils.Instance.VRDebugLog("Oculus: Error getting logged in user. Error Message"+
                //                            msg.GetError().Message,Color.red);
            }
            else
            {
                userID = msg.Data.ID.ToString(); // do not use msg.Data.OculusID;
                                                 //textuserid.text = userID;
                GetUserProof();
                userName = msg.GetUser().DisplayName;
                aliasName = msg.GetUser().OculusID.ToString();
                LocalPlayerData.PlayerName = msg.GetUser().OculusID.ToString();
                LocalPlayerData.playerData.SetPlayerData(msg.Data.ID.ToString(),
                                                               msg.GetUser().DisplayName,
                                                               msg.GetUser().OculusID.ToString());

                Debug.Log("Oculus Username : " + LocalPlayerData.playerData.userName);
                OnLoginSuccess?.Invoke(msg.Data);
            }
        }

        void GetUserProof()
        {
            Oculus.Platform.Users.GetUserProof().OnComplete(OnUserProofCallback);
        }

        private void OnUserProofCallback(Message<UserProof> msg)
        {
            if (msg.IsError)
            {
                Debug.LogErrorFormat("Oculus: Error getting user proof. Error Message: {0}",
                    msg.GetError().Message);
            }
            else
            {
                oculusNonce = msg.Data.Value;
                UserPassedEntitlementCheck?.Invoke();
            }
        }

        private void QuitAppOnFailure()
        {
            // Implements a default behavior for an entitlement check failure -- log the failure and exit the app.
            Debug.LogError("Oculus user entitlement check failed. Exiting now...");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            UnityEngine.Application.Quit();
#endif
        }
    }
}