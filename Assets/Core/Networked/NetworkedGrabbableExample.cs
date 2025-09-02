using UnityEngine;
using Fusion;

public class NetworkedGrabbableExample : NetworkBehaviour
{
    [SerializeField] private GameObject grabbablePrefab;
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;
    [SerializeField] private Vector3 spawnRotation = Vector3.zero;

    public override void Spawned()
    {
        if (HasStateAuthority)
        {
            // Spawn the grabbable object
            var runner = Object.Runner;
            var position = spawnPosition;
            var rotation = Quaternion.Euler(spawnRotation);
            
            runner.Spawn(grabbablePrefab, position, rotation, Object.InputAuthority);
        }
    }
} 