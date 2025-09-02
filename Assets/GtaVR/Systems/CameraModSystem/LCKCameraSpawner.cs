using Liv.Lck.Tablet;
using PlayerServices;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LCKCameraSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _LCKCamera;
    // Start is called before the first frame update
    void Start()
    {
        GameServiceManager.TryGetService(out PlayerService service, OnServiceFound);
    }

    private void OnServiceFound(IService service)
    {
        if (service is PlayerService servicePlayer)
        {
            servicePlayer.TryGetLocalPlayerController(out PlayerController playerController, OnPlayerControllerSpawned);
        }
    }

    private void OnPlayerControllerSpawned(PlayerController playerController)
    {
        Instantiate(_LCKCamera, transform.position, transform.rotation);
    }
}
