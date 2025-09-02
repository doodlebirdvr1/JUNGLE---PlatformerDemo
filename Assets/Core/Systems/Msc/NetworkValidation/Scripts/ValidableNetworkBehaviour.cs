using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ValidableNetworkBehaviour : NetworkBehaviour
{
    /// <summary>
    /// Local spawn validation to check if using network values outside of update, it's a protection against crashes when call happens before Spawn
    /// </summary>
    public virtual bool isValid { get; set; } = false;

    public override void Spawned()
    {
        base.Spawned();
        isValid = true;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        isValid = false;
        base.Despawned(runner, hasState);
    }
}
