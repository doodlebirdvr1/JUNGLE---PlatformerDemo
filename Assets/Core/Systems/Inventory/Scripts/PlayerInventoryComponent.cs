using PlayerServices.Players;
using PlayerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Inventories.IInventory;

namespace Inventories
{
    /// <summary>
    /// Boilerplate for player inventory, allowing access to the <see cref="PlayerInventory"/> of <see cref="PlayerController"/> without going through the provider chain of events
    /// </summary>
    public class PlayerInventoryComponent : MonoBehaviour
    {
        public PlayerInventory inventory;
        private PlayerService _playerService;
        private InitalizationHandler OnInventoryReady;
        public bool IsReady => inventory != null && inventory.isInitialized;

        public void ExecuteOrSubscribeToOnInitialize(InitalizationHandler OnInventoryReady)
        {
            this.OnInventoryReady = OnInventoryReady;

            if (GameServiceManager.TryGetService(out _playerService, OnServiceFound))
            {
                OnServiceFound(_playerService);
            }
        }

        private void OnDestroy()
        {
            if (_playerService != null)
            {
                _playerService.OnPlayerControllerRegistered -= PlayerService_OnPlayerControllerRegistered;
            }
        }

        private void OnServiceFound(IService service)
        {
            if (service is PlayerService playerService)
            {
                _playerService = playerService;
                _playerService.TryGetLocalPlayerController(out _, PlayerService_OnPlayerControllerRegistered);
            }
        }

        private void PlayerService_OnPlayerControllerRegistered(PlayerController playerController)
        {
            inventory = playerController.inventory;
            inventory.ExecuteOrSubscribeToOnInitialize(OnInventoryReady);
            OnInventoryReady = null;
        }
    }
}