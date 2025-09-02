using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Despawner : NetworkBehaviour
{
    [SerializeField]
    private ScaleAnimatedEffect _animatedDestructionEffectPrefab;
    [SerializeField]
    private float _timeToDespawn = 1;
    private Fusion.TickTimer _tickTimer = Fusion.TickTimer.None;

    public override void Spawned()
    {
        base.Spawned();
        _tickTimer = Fusion.TickTimer.CreateFromSeconds(Runner, _timeToDespawn);
    }

    public override void FixedUpdateNetwork()
    {
        base.FixedUpdateNetwork();
        if (HasStateAuthority && _tickTimer.Expired(Runner))
        {
            Runner.Despawn(Object);
        }
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        base.Despawned(runner, hasState);
        ScaleAnimatedEffect animatedDestructionEffect = Instantiate(_animatedDestructionEffectPrefab, transform.position, transform.rotation);
    }
}
