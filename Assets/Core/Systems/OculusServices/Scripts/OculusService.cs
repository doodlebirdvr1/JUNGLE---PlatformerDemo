using Oculus.Platform;
using Oculus.Platform.Models;
using System;
using UnityEngine;

namespace Core.Systems.OculusServices
{
    public class OculusService : MonoBehaviour, IService
    {
        public string userID { get; private set; }
        public string userName { get; private set; }
        public string aliasName { get; private set; }
        public bool isEntitled { get; private set; }
        public bool isInitialized => Oculus.Platform.Core.IsInitialized();

        public delegate void LoginHandler(User user);

        public event Action OnInitializationSuccess;
        public event Action OnInitializationFailure;
        public event Action OnEntitlementCheckSuccess;
        public event Action OnEntitlementCheckFailure;
        public event LoginHandler OnLoginSuccess;

        public OculusIAP store { get; private set; } = new OculusIAP();

        private void Awake()
        {
            transform.parent = null;
            DontDestroyOnLoad(gameObject);
            GameServiceManager.RegisterService(this);
            Initialize();
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }

        private void Initialize()
        {
            if (!Oculus.Platform.Core.IsInitialized())
            {
                try
                {
                    Oculus.Platform.Core.AsyncInitialize().OnComplete(InitializeCallback);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Exception occurred during OvrPlatform init - {e.Message}");
                    OnInitializationFailure?.Invoke();
                }
            }
        }

        private void InitializeCallback(Message<PlatformInitialize> msg)
        {
            if (msg == null)
            {
                Debug.LogError("OvrPlatform init failed - null message received");
                OnInitializationFailure?.Invoke();
                return;
            }

            if (msg.IsError)
            {
                Debug.LogError($"OvrPlatform init resulted in failure. - {msg.GetError().Message}");
                OnInitializationFailure?.Invoke();
                return;
            }

            if (msg.Data == null)
            {
                Debug.LogError("OvrPlatform init failed - null data received");
                OnInitializationFailure?.Invoke();
                return;
            }

            if (msg.Data.Result != PlatformInitializeResult.Success)
            {
                Debug.LogError($"OvrPlatform init resulted in failure. - {msg.Data.Result}");
                OnInitializationFailure?.Invoke();
                return;
            }

            try
            {
                EntitlementCheck();
                GetAgeCategory();
                store.Initialize();
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
            }

            OnInitializationSuccess?.Invoke();
        }

        private void GetLoggedInUser()
        {
            Users.GetLoggedInUser().OnComplete(LoginCallback);
        }

        private void EntitlementCheck()
        {
            Entitlements.IsUserEntitledToApplication().OnComplete(EntitlementCheckCallback);
        }

        private void GetAgeCategory()
        {
            // Get the age category of the currently logged-in user.
            // Needed when the application is designed for mixed ages.
            UserAgeCategory.Get().OnComplete(OnAgeCategoryCallback);
        }

        private void EntitlementCheckCallback(Message msg)
        {
            if (!msg.IsError)
            {
                Debug.Log("You are entitled to use this app.");
                OnEntitlementCheckSuccess?.Invoke();
                GetLoggedInUser();
            }
            else
            {
                Debug.LogError("You are NOT entitled to use this app.");
                OnEntitlementCheckFailure?.Invoke();
            }
        }

        private void LoginCallback(Message<User> msg)
        {
            if (msg.IsError)
            {
                Debug.LogErrorFormat("Oculus: Error getting logged in user. Error Message: {0}", msg.GetError().Message);
            }
            else
            {
                userID = msg.Data.ID.ToString();
                userName = msg.GetUser().DisplayName;
                aliasName = msg.GetUser().OculusID.ToString();
                LocalPlayerData.PlayerName = aliasName;
                LocalPlayerData.playerData.SetPlayerData(userID, userName, aliasName);
                Debug.Log("Oculus Username : " + LocalPlayerData.playerData.userName);
                OnLoginSuccess?.Invoke(msg.Data);
            }
        }

        private void OnAgeCategoryCallback(Message<UserAccountAgeCategory> msg)
        {
            if (msg.IsError)
            {
                Debug.LogError($"Oculus: Error getting user age category. Error Message: {msg.GetError().Message}");
            }
            else
            {
                Debug.Log("Age Category getted successfully: " + msg.Data.AgeCategory.ToString());
            }
        }
    }
}