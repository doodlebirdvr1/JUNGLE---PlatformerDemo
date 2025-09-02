using Fusion;
using PlayerServices.Players;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PlayerServices
{
    //TODO: extend this to network players
    public class PlayerService : MonoBehaviour, IService
    {
        private PlayerController _localPlayerController = null;
        public PlayerControllable _localPlayerControllable = null;

        private Dictionary<PlayerRef, PlayerControllable> playerControllables = new Dictionary<PlayerRef, PlayerControllable>();

        public delegate void PlayerControllableRegistractionHandler(PlayerControllable playerControllable);
        public delegate void PlayerControllerRegistractionHandler(PlayerController playerController);

        public event PlayerControllerRegistractionHandler OnPlayerControllerRegistered;
        public event PlayerControllerRegistractionHandler OnPlayerControllerUnregister;

        public event PlayerControllableRegistractionHandler OnRegistered;
        public event PlayerControllableRegistractionHandler OnUnregistered;

        private void Start()
        {
            GameServiceManager.RegisterService(this);
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }

        #region PlayerControllable

        public void RegisterPlayerControllable(PlayerControllable playerControllable)
        {
            if (playerControllables.ContainsKey(playerControllable.Object.InputAuthority))
            {
                playerControllables[playerControllable.Object.InputAuthority] = playerControllable;
            }
            else
            {
                playerControllables.Add(playerControllable.Object.InputAuthority, playerControllable);
            }

            if (playerControllable.HasStateAuthority)
            {
                _localPlayerControllable = playerControllable;
                Debug.Log("Register controllable");
            }

            OnRegistered?.Invoke(playerControllable);
        }

        public void UnregisterPlayerControllable(PlayerControllable playerControllable)
        {
            if (playerControllables.Remove(playerControllable.Object.InputAuthority))
            {
                Debug.Log("Player Controllable unregistered");
                OnUnregistered?.Invoke(playerControllable);
            }
        }

        public bool TryGetPlayerControllable(PlayerRef playerRef, out PlayerControllable playerControllable)
        {
            return playerControllables.TryGetValue(playerRef, out playerControllable);
        }

        public List<PlayerControllable> GetPlayerControllables()
        {
            return playerControllables.Values.ToList();
        }


        #endregion


        //TODO:Clean up later using a better pattern

        #region Local Player

        public void RegisterPlayerController(PlayerController playerController)
        {
            _localPlayerController = playerController;
            OnPlayerControllerRegistered?.Invoke(playerController);
        }

        public void UnregisterPlayerController(PlayerController playerController)
        {
            _localPlayerController = null;
            OnPlayerControllerUnregister?.Invoke(playerController);

        }

        public bool TryGetLocalPlayerController(out PlayerController playerController, PlayerControllerRegistractionHandler latePlayerRegistrationCallback = null)
        {
            if (_localPlayerController == null)
            {
                OnPlayerControllerRegistered += latePlayerRegistrationCallback;
            }
            else
            {
                latePlayerRegistrationCallback?.Invoke(_localPlayerController);
            }

            playerController = _localPlayerController;
            return playerController != null;
        }

        public bool TryGetLocalPlayerControllable(out PlayerControllable playerControllable)
        {
            playerControllable = _localPlayerControllable;

            return playerControllable != null;
        }

        #endregion
    }
}