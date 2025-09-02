using UnityEngine;
using TMPro;
using Core.Networking;
using NaughtyAttributes;

namespace Core.Systems.Computer
{
    public class ComputerService : MonoBehaviour, IService
    {
        #region Inspector Fields
        [Header("References")]
        [SerializeField] private TextMeshProUGUI currentSessionCodeText;
        [SerializeField] private TextMeshProUGUI joinSessionCodeText;
        [SerializeField] private TextMeshProUGUI statusText;

        [SerializeField] private GameObject[] numberButtons;
        [SerializeField] private GameObject joinPublicButton;
        [SerializeField] private GameObject clearButton;
        [SerializeField] private GameObject enterButton;

        [Header("Settings")]
        [SerializeField] private int maxCodeLength = 6;
        [SerializeField] private float statusMessageDuration = 3f;
        #endregion

        #region Private Fields
        public string currentCode = "";
        private bool isProcessing = false;
        private bool isInitialized = false;
        private BasicConnection connectionService;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            ValidateReferences();
            GameServiceManager.RegisterService(this);
        }

        private void Start()
        {
            if (GameServiceManager.TryGetService(out BasicConnection connectionService, OnConnectionServiceFound))
            {
                OnConnectionServiceFound(connectionService);
            }
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
            if (connectionService != null)
            {
                connectionService.OnDisconnectAndShutdown.RemoveListener(OnDisconnected);
                connectionService.OnConnect.RemoveListener(OnConnected);
                
                // Reset the random session switch to true when exiting if it is true before
                //if (connectionService.SessionConfig != null)
                //{
                //    if (!connectionService.SessionConfig.isRandomSessionSwitchActive)
                //    {
                //        connectionService.SessionConfig.isRandomSessionSwitchActive = true;
                //    }
                //}
            }
        }
        #endregion

        #region Connection Management
        private void OnConnectionServiceFound(IService service)
        {
            isInitialized = true;
            connectionService = service as BasicConnection;
            if (connectionService != null)
            {
                connectionService.OnDisconnectAndShutdown.AddListener(OnDisconnected);
                connectionService.OnConnect.AddListener(OnConnected);
                UpdateConnectionStatus();
            }
        }

        private void OnDisconnected()
        {
            UpdateStatus("Disconnected", Color.red);
            UpdateCurrentSessionCode("");
            SetProcessing(false);
        }

        private void OnConnected()
        {
            UpdateStatus("Connected", Color.green);
            joinSessionCodeText.text = "";  
            SetProcessing(false);
        }

        private void UpdateConnectionStatus()
        {
            if (connectionService == null) return;

            switch (connectionService.currConnectionStatus)
            {
                case BasicConnectionStatus.Offline:
                    UpdateStatus("Offline", Color.red);
                    SetProcessing(false);
                    break;
                case BasicConnectionStatus.Connecting:
                    UpdateStatus("Connecting...", Color.yellow);
                    SetProcessing(true);
                    break;
                case BasicConnectionStatus.Connected:
                    UpdateStatus("Connected", Color.green);
                    SetProcessing(false);
                    break;
            }
        }
        #endregion

        #region Input Handling
        public void OnNumberPressed(int number)
        {
            if (!isInitialized || isProcessing || currentCode.Length >= maxCodeLength) return;

            currentCode += number.ToString();
            UpdateJoinSessionCode();
        }

        public void OnClearPressed()
        {
            if (!isInitialized || isProcessing) return;
            currentCode = "";
            UpdateJoinSessionCode();
        }

        [Button]
        public async void OnPublicPressed()
        {
            if (!isInitialized || isProcessing) return;

            SetProcessing(true);
            UpdateStatus("Connecting to public session...", Color.yellow);

            if (connectionService != null)
            {
                LocalPlayerData.LastSessionName = "";
                LocalPlayerData.isPrivateSession = true;


                connectionService.LoadLoadingScene(currentCode);

            }
            else
            {
                UpdateStatus("Connection service not found", Color.red);
                SetProcessing(false);
            }
        }

        [Button]
        public async void OnEnterPressed()
        {
            if (!isInitialized || isProcessing || string.IsNullOrEmpty(currentCode)) return;

            SetProcessing(true);
            UpdateStatus("Connecting...", Color.yellow);

            if (connectionService != null)
            {
                try
                {
                    LocalPlayerData.LastSessionName = currentCode;
                    LocalPlayerData.isPrivateSession = true;


                    connectionService.LoadLoadingScene(currentCode);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to join session: {e.Message}");
                    UpdateStatus("Failed to connect", Color.red);
                    SetProcessing(false);
                }
            }
            else
            {
                UpdateStatus("Connection service not found", Color.red);
                SetProcessing(false);
            }
        }
        #endregion

        #region UI Updates
        private void UpdateJoinSessionCode()
        {
            if (joinSessionCodeText == null) return;

            if (string.IsNullOrEmpty(currentCode))
            {
                joinSessionCodeText.text = "";
            }
            else
            {
                joinSessionCodeText.text = currentCode;
            }
        }

        public void UpdateCurrentSessionCode(string code)
        {
            if (currentSessionCodeText == null) return;

            // Check if the session name is longer than a UUID (36 characters)
            if (code.Length >= 36)
            {
                currentSessionCodeText.text = "PUBLIC";
            }
            else
            {
                // Remove the space and number from the session name for display
                string displayCode = code;
                int spaceIndex = code.LastIndexOf(' ');
                if (spaceIndex > 0)
                {
                    displayCode = code.Substring(0, spaceIndex);
                }
                currentSessionCodeText.text = displayCode;
            }
        }

        public void UpdateStatus(string message, Color color)
        {
            if (statusText != null)
            {
                statusText.text = message;
                statusText.color = color;
            }
        }

        private System.Collections.IEnumerator ClearStatusAfterDelay()
        {
            yield return new WaitForSeconds(statusMessageDuration);
            if (statusText != null)
            {
                statusText.text = "";
            }
        }
        #endregion

        #region State Management
        public void SetProcessing(bool processing)
        {
            isProcessing = processing;
        }
        #endregion

        #region Validation
        private void ValidateReferences()
        {
            if (currentSessionCodeText == null)
                Debug.LogError("Current Session Code Text reference is missing!");
            if (joinSessionCodeText == null)
                Debug.LogError("Join Session Code Text reference is missing!");
            if (statusText == null)
                Debug.LogError("Status Text reference is missing!");
        }
        #endregion
    }
} 