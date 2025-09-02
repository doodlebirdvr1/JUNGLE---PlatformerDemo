using PlayerServices;
using PlayerServices.Players;
using AI;
using UnityEngine;

public class NearbyNPCProximitySensor : ProximitySensor<AIController>
{
    private PlayerService _playerService;
    private PlayerController _playerController;

    private void Start()
    {
        if (GameServiceManager.TryGetService(out _playerService, OnLocalPlayerServiceReady))
        {
            OnLocalPlayerServiceReady(_playerService);
        }
    }

    private void OnLocalPlayerServiceReady(IService service)
    {
        _playerService = service as PlayerService;

        if (_playerService == null || !_playerService.TryGetLocalPlayerController(out _playerController))
        {
            Debug.LogError("Error retrieving player controller.");
        }
    }

    protected override void OnEnter(AIController npc)
    {
        if (_playerController != null)
        {
            npc.RegisterNearbyPlayer(_playerController);
        }
    }

    protected override void OnExit(AIController npc)
    {
        if (_playerController != null)
        {
            npc.UnregisterNearbyPlayer(_playerController);
        }
    }
}