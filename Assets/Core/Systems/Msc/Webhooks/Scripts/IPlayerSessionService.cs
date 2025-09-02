using UnityEngine;

namespace Core.Systems.Webhooks
{
    public interface IPlayerSessionService : IService
    {
        void PlayerJoined(string playerId, string playerName);
    }
} 