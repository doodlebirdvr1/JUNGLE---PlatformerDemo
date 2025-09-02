using Fusion;
using Interactions;
using MyGame.Networking;
using System.Collections;
using TradeSystem;
using UnityEngine;
using UnityEngine.XR;

public class NetworkedProductSpawner : NetworkBehaviour
{
    [SerializeField]
    private NetworkObject item_Prefab;
    public float itemCost = 5f;
    bool isSpawned = false;

    [Header("Cooldown Settings")]
    [SerializeField] private float cooldownDuration = 1f;
    private float lastSpawnTime;
    private bool isOnCooldown => Time.time - lastSpawnTime < cooldownDuration;

    public void Interact(StoreInteractor storeInteractor)
    {
        if (!storeInteractor.networkHand.LocalHardwareHand.isGrabbing)
        {
            return;
        }

        PlayerEconomyService economyService = null;

        if (GameServiceManager.TryGetService(out economyService) && economyService.CanAfford(itemCost))
        {
            NetworkObject spawnedItem = Runner.Spawn(item_Prefab, transform.position);
            economyService.DeductMoney(itemCost);
            isSpawned = true;
            lastSpawnTime = Time.time;
            StartCoroutine(ResetSpawnState());
        }
    }

    private IEnumerator ResetSpawnState()
    {
        yield return new WaitForSeconds(cooldownDuration);
        isSpawned = false;
    }

    public bool IsValid()
    {
        return !isSpawned && !isOnCooldown;
    }
}