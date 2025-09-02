using Core.Networking;
using Fusion;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Systems.Webhooks
{
    public class PlayerSessionWebhookService : MonoBehaviour, IService, IPlayerSessionService
    {
        private bool isInitialized = false;
        private Dictionary<string, PlayerSession> activeSessions = new Dictionary<string, PlayerSession>();
        private BasicConnection _connectionService;
        private DiscordWebhookHelper _webhookHelper;

        private void Awake()
        {
            Debug.Log("PlayerSessionWebhookService initializing...");
            
            // Register with GameServiceManager
            GameServiceManager.RegisterService(this);
            
            // Get the webhook helper
            _webhookHelper = GetComponent<DiscordWebhookHelper>();
            if (_webhookHelper == null)
            {
                Debug.LogError("DiscordWebhookHelper not found on the same GameObject!");
                return;
            }
            
            if (GameServiceManager.TryGetService(out BasicConnection connectionService))
            {
                OnConnectionServiceFound(connectionService);
            }
            else
            {
                Debug.LogWarning("BasicConnection service not found, will try to register later");
            }

            isInitialized = true;
            Debug.Log("PlayerSessionWebhookService initialized");
        }

        private void OnConnectionServiceFound(IService service)
        {
            _connectionService = service as BasicConnection;
            if (_connectionService != null)
            {
                _connectionService.OnLocalPlayerJoin.AddListener(OnLocalPlayerJoin);
                Debug.Log("Connected to BasicConnection service");
            }
        }

        void OnLocalPlayerJoin(Fusion.PlayerRef playerRef)
        {
            string playerName = LocalPlayerData.PlayerName ?? $"Player_{playerRef.PlayerId}";
            Debug.Log($"Local player joined: {playerName} (ID: {playerRef.PlayerId})");
            Debug.Log($"LocalPlayerData - PlayfabId: {LocalPlayerData.PlayfabId}, PlayerName: {LocalPlayerData.PlayerName}, LastSessionName: {LocalPlayerData.LastSessionName}");
            PlayerJoined(playerRef.PlayerId.ToString(), playerName);
        }

        public void PlayerJoined(string playerId, string playerName)
        {
            if (!isInitialized)
            {
                Debug.LogWarning("PlayerSessionWebhookService not initialized yet");
                return;
            }
            
            if (activeSessions.ContainsKey(playerId))
            {
                Debug.LogWarning($"Player {playerName} (ID: {playerId}) already has an active session");
                return;
            }

            // Add null checks and fallback values
            string playfabId = !string.IsNullOrEmpty(LocalPlayerData.PlayfabId) ? LocalPlayerData.PlayfabId : "Unknown";
            string playerNameValue = !string.IsNullOrEmpty(LocalPlayerData.PlayerName) ? LocalPlayerData.PlayerName : playerName;
            string sessionName = !string.IsNullOrEmpty(LocalPlayerData.LastSessionName) ? LocalPlayerData.LastSessionName : "Unknown";

            var session = new PlayerSession
            {
                PlayfabId = playfabId,
                PlayerName = playerNameValue,
                SessionName = sessionName,
                JoinTime = DateTime.UtcNow
            };

            Debug.Log($"Creating session with - PlayfabId: {session.PlayfabId}, PlayerName: {session.PlayerName}, SessionName: {session.SessionName}");

            activeSessions[playerId] = session;
            // Send player joined message
            string message = $"🎮 Player Joined\n" +
                           $"👤 Name: {session.PlayerName}\n" +
                           $"🆔 Playfab ID: {session.PlayfabId}\n" +
                           $"🎯 Session: {session.SessionName}";
            _webhookHelper.SendMessage(message);
        }

        private void OnDestroy()
        {
            if (_connectionService != null)
            {
                _connectionService.OnLocalPlayerJoin.RemoveListener(OnLocalPlayerJoin);
            }
            GameServiceManager.UnregisterService(this);
            Debug.Log("PlayerSessionWebhookService destroyed");
        }
    }

    [Serializable]
    public class PlayerSession
    {
        public string PlayfabId;
        public string PlayerName;
        public string SessionName;
        public DateTime JoinTime;

        public override string ToString()
        {
            return $"🎮 Player Session\n" +
                   $"👤 Name: {PlayerName}\n" +
                   $"🆔 Playfab ID: {PlayfabId}\n" +
                   $"🎯 Session ID: {SessionName}\n" +
                   $"⏰ Join Time: {JoinTime:yyyy-MM-dd HH:mm:ss} UTC";
        }
    }
} 