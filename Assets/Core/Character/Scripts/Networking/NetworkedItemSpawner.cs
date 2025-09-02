using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkedItemSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject item_Prefab;


    public NetworkObject SpawnNetworkedItem()
    {
        NetworkObject spawnedItem = Runner.Spawn(item_Prefab, transform.position);
        return spawnedItem;
    }
}
