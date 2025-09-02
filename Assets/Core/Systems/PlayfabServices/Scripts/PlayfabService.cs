using Core.Systems.OculusServices;
using Fusion;
using Inventories;
using Oculus.Platform.Models;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.EconomyModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlayerServices
{
    /// <summary>
    /// Basic playfab service, provides the ability to interact with the <see cref="PlayFab"/> SDK after logging in successfully
    /// </summary>
    public class PlayfabService : MonoBehaviour, IService
    {
        public const string CURRENCY_TYPE = "currency";
        public const string CATALOG_TYPE = "catalogItem";

        public delegate void LoginSuccessHandler(string username);
        public delegate void LoginFailureHandler();
        public delegate void CurrencyUpdateHandler(string id, int amount);

        public event LoginSuccessHandler OnLoginSucceeded;
        public event LoginFailureHandler OnLoginFailed;
        private string _playfabId = string.Empty;

        private OculusService _oculusService;
        //caching Oculus user for later use since oculus service is destroyed on scene change (should change that)
        private User _oculusUser;

        public List<InventoryItem> items = new List<InventoryItem>();
        [SerializeField]
        private string _userPrefix;
        [Header("Debugging in editor only")]
        [SerializeField]
        private string _loginID = string.Empty;
        [SerializeField]
        private bool _isDebugMode = false;

        private void Awake()
        {
            transform.parent = null;
            DontDestroyOnLoad(gameObject);

#if UNITY_EDITOR

            if (_isDebugMode)
            {
                Login(_loginID);
                return;
            }
#endif
            if (GameServiceManager.TryGetService(out _oculusService, OnServiceFound))
            {
                OnServiceFound(_oculusService);
            }
        }

        private void OnDestroy()
        {
            if (_oculusService != null)
            {
                _oculusService.OnLoginSuccess -= OnOculusLoginSuccessful;
            }

            GameServiceManager.UnregisterService(this);
        }

        private void OnServiceFound(IService service)
        {
            if (service is OculusService oculusService)
            {
                _oculusService = oculusService;
                if (!string.IsNullOrEmpty(_oculusService.userID))
                {
                    Login(_userPrefix + _oculusService.userID);
                }
                else
                {
                    _oculusService.OnLoginSuccess += OnOculusLoginSuccessful;
                }
            }
        }

        private void OnOculusLoginSuccessful(User user)
        {
            _oculusUser = user;
            Login(_userPrefix + user.ID.ToString());
            _oculusService.OnLoginSuccess -= OnOculusLoginSuccessful;

        }

        #region Login

        private void Login(string customID)
        {
            LoginWithCustomIDRequest request = new LoginWithCustomIDRequest { CustomId = customID, CreateAccount = true };
            PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
        }

        private void OnLoginSuccess(LoginResult result)
        {
            _playfabId = result.PlayFabId;
            LocalPlayerData.PlayfabId = _playfabId;
            Debug.Log("Play fab Id:" + _playfabId);

            if (_oculusService != null)
            {
                UpdateDisplayName(_oculusUser.DisplayName);
            }

            GetUserInventory();
        }

        private void OnLoginFailure(PlayFabError error)
        {
            //if this never prints it's because of mult-threading, need to add try-catch for the original call
            Debug.LogError(error.GenerateErrorReport());
        }

        #endregion

        #region Player Data

        public void UpdateDisplayName(string username, Action OnSuccess = null, Action OnFailure = null)
        {
            UpdateUserTitleDisplayNameRequest request = new UpdateUserTitleDisplayNameRequest { DisplayName = _oculusUser.DisplayName };

            PlayFabClientAPI.UpdateUserTitleDisplayName(request,
                (UpdateUserTitleDisplayNameResult result) =>
                {
                    OnSuccess?.Invoke();
                },
                (PlayFabError error) =>
                {
                    Debug.LogError(error.GenerateErrorReport());
                    OnFailure?.Invoke();
                });
        }

        public void ClientGetTitleData<T>(string id, Action<T> OnSuccess = null, Action<T> OnFailure = null)
        {
            PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(),
                result =>
                {
                    if (result.Data == null || !result.Data.ContainsKey(id))
                    {
                        OnFailure?.Invoke(default);
                    }
                    else
                    {
                        T value = JsonUtility.FromJson<T>(result.Data[id]);

                        if (value != null)
                        {
                            OnSuccess?.Invoke(value);
                        }
                        else
                        {
                            OnFailure?.Invoke(default);
                        }

                    }
                },
                error =>
                {
                    OnFailure?.Invoke(default);
                    Debug.LogError(error.GenerateErrorReport());
                }
            );
        }

        public void ClientUpdatePlayerData(Dictionary<string, string> data, Action OnSuccess = null, Action OnFailure = null)
        {
            UpdateUserDataRequest request = new UpdateUserDataRequest { Data = data };

            PlayFabClientAPI.UpdateUserData(request,
                result =>
                {
                    OnSuccess?.Invoke();
                },
                error =>
                {
                    OnFailure?.Invoke();
                    Debug.LogError(error.GenerateErrorReport());
                }
            );
        }

        public void GetUserDataByID<T>(string id, Action<T> OnSuccess = null, Action<T> OnFailure = null)
        {
            List<string> keys = new List<string>();
            keys.Add(id);

            PlayFabClientAPI.GetUserData(new GetUserDataRequest()
            {
                PlayFabId = _playfabId,
                Keys = keys
            }, result =>
            {

                if (result.Data == null || !result.Data.ContainsKey(id))
                {
                    OnFailure?.Invoke(default);
                }
                else
                {
                    T value = JsonUtility.FromJson<T>(result.Data[id].Value);

                    if (value != null)
                    {
                        OnSuccess?.Invoke(value);
                    }
                    else
                    {
                        OnFailure?.Invoke(default);
                    }

                }
            }, (error) =>
            {
                OnFailure?.Invoke(default);
                Debug.LogError(error.GenerateErrorReport());
            });
        }

        #endregion

        #region Inventory Data


        public void GetUserInventory(Action onSuccess = null)
        {
            GetInventoryItemsRequest request = new GetInventoryItemsRequest
            {
                Count = 50
            };

            PlayFabEconomyAPI.GetInventoryItems(request, result =>
            {
                items = result.Items;

                //Only become an available service if player can login successfully  and got their inventory 
                if (!GameServiceManager.TryGetService(out PlayfabService service))
                {
                    GameServiceManager.RegisterService(this);
                }
                onSuccess?.Invoke();
            }, error =>
            {
                Debug.LogError("Failed to get user inventory: " + error.GenerateErrorReport());
            });
        }

        /// <summary>
        /// Adds item by id from playfab, immediately removed from local references even if the call fails
        /// </summary>
        /// <param name="itemId">Item Id</param>
        /// <param name="amount">amount to add</param>
        public void AddUserItem(string itemId, int amount = 1, string stackId = "default", Action OnSuccess = null, Action OnFailure = null)
        {
            InventoryItemReference item = new InventoryItemReference
            {
                Id = itemId,
                StackId = stackId,
            };

            AddInventoryItemsRequest request = new AddInventoryItemsRequest
            {
                Amount = amount,
                Item = item,
            };

            PlayFabEconomyAPI.AddInventoryItems(request, result =>
            {
                OnSuccess?.Invoke();

            }, error =>
            {
                OnFailure?.Invoke();
                Debug.LogError("Failed to add item " + error.GenerateErrorReport());
            });
        }

        /// <summary>
        /// Remove item by id from playfab, immediately removed from local references even if the call fails
        /// </summary>
        /// <param name="itemId">Item Id</param>
        /// <param name="amount">amount to remove</param>
        public void RemoveUserItem(string itemId, int amount = 1, string stackId = "default", Action OnSuccess = null, Action OnFailure = null)
        {
            InventoryItemReference item = new InventoryItemReference
            {
                Id = itemId,
                StackId = stackId,
            };

            SubtractInventoryItemsRequest request = new SubtractInventoryItemsRequest
            {
                Item = item,
                Amount = amount
            };

            PlayFabEconomyAPI.SubtractInventoryItems(request, result =>
            {
                OnSuccess?.Invoke();

            }, error =>
            {
                OnFailure?.Invoke();
                Debug.LogError("Failed to remove item " + error.GenerateErrorReport());
            });
        }

        /// <summary>
        /// allow adding display properties to an item 
        /// </summary>
        /// <param name="item">Item id</param>
        /// <param name="displayProperty">dictionary of informmation</param>
        /// <param name="OnSuccess"></param>
        /// <param name="OnFailure"></param>
        public void UpdateUserItem(InventoryItem item, Dictionary<string, string> displayProperty = null, Action OnSuccess = null, Action OnFailure = null)
        {
            throw new NotImplementedException();

            if (item.DisplayProperties != null)
            {
                item.DisplayProperties = displayProperty;
            }

            UpdateInventoryItemsRequest request = new UpdateInventoryItemsRequest
            {
                Item = item,
            };

            PlayFabEconomyAPI.UpdateInventoryItems(request, result =>
            {
                OnSuccess?.Invoke();

            }, error =>
            {
                OnFailure?.Invoke();
                Debug.LogError("Failed to remove item " + error.GenerateErrorReport());
            });
        }

        #endregion
    }
}