using Core.Networking;
using Fusion;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Systems.Webhooks
{
    public class GameSessionWebhookService : MonoBehaviour, IService
    {
        private bool isInitialized = false;
        private BasicConnection _connectionService;
        private DiscordWebhookHelper _webhookHelper;
        private List<SessionInfo> sessionList = new List<SessionInfo>();
        private int totalPlayers = 0;
        private DateTime lastUpdateTime = DateTime.MinValue;
        private const float UPDATE_INTERVAL = 30f; // Update every 30 seconds

        private void Awake()
        {
            Debug.Log("GameSessionWebhookService initializing...");
            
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
            Debug.Log("GameSessionWebhookService initialized");
        }

        private void OnConnectionServiceFound(IService service)
        {
            _connectionService = service as BasicConnection;
            if (_connectionService != null)
            {
                _connectionService.OnSessionListUpdatedEvent.AddListener(OnSessionListUpdated);
                Debug.Log("Connected to BasicConnection service");
            }
        }

        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
        {
            if (!isInitialized) return;

            this.sessionList = sessionList;
            int previousTotal = totalPlayers;
            totalPlayers = 0;

            foreach (var session in sessionList)
            {
                Debug.Log($"Session: {session.Name} | Players: {session.PlayerCount}/{session.MaxPlayers}");
                totalPlayers += session.PlayerCount;
            }

            Debug.Log($"Total players across all sessions: {totalPlayers}");

            // Only send webhook if enough time has passed or player count changed significantly
            if (ShouldSendUpdate(previousTotal))
            {
                SendPlayerCountUpdate(previousTotal);
            }
        }

        private bool ShouldSendUpdate(int previousTotal)
        {
            // Send update if:
            // 1. It's been more than UPDATE_INTERVAL seconds since last update
            // 2. Player count changed by more than 5 players
            return (DateTime.UtcNow - lastUpdateTime).TotalSeconds >= UPDATE_INTERVAL ||
                   Math.Abs(totalPlayers - previousTotal) >= 5;
        }

        private void SendPlayerCountUpdate(int previousTotal)
        {
            string changeEmoji = totalPlayers > previousTotal ? "📈" : totalPlayers < previousTotal ? "📉" : "➡️";
            string changeText = totalPlayers != previousTotal 
                ? $" (Changed from {previousTotal})" 
                : "";

            string message = $"🎮 Game Session Status\n" +
                           $"👥 Total Players: {totalPlayers+1}\n" +
                           $"🎯 Active Sessions: {sessionList.Count+1}\n" +
                           $"⏰ Last Updated: {DateTime.UtcNow:HH:mm:ss} UTC";

            _webhookHelper.SendMessage(message);
            lastUpdateTime = DateTime.UtcNow;
        }

        private void OnDestroy()
        {
            if (_connectionService != null)
            {
                _connectionService.OnSessionListUpdatedEvent.RemoveListener(OnSessionListUpdated);
            }
            GameServiceManager.UnregisterService(this);
            Debug.Log("GameSessionWebhookService destroyed");
        }
    }
} 