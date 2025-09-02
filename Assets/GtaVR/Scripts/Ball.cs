using System;
using DamageSystem;
using Fusion;
using UnityEngine;

public enum BallType { Basketball, SoccerBall}

public class Ball : NetworkBehaviour, IPushable, IDamageable
{
    [SerializeField]
    private Rigidbody _rigidBody;

    public BallType BallType;

    public Action OnImpulse;

    public virtual void Impulse(Vector3 force)
    {
        if (HasStateAuthority)
        {
            ApplyImpulse(force);
        }
        else
        {
            RPC_Impulse(force);
        }
    }

    private void ApplyImpulse(Vector3 force)
    {
        if (_rigidBody != null)
        {
            _rigidBody.isKinematic = false;
            _rigidBody.linearVelocity = force * additionalPushMultiplier;
        }
    }

    [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
    private void RPC_Impulse(Vector3 force)
    {
        ApplyImpulse(force);
    }

    public bool IsValid()
    {
        return true;
    }

    // IDamageable stuff, only needed because MeleeWeapon requires the thing to push to be a IDamageable
    // I preferred having useless code rather than needing 1 Detector for IDamageable and 1 for IPushable.
    public NetworkObject NetworkObject { get; }
    public float health { get; }
    public int hits { get; }
    [field: SerializeField]
    public float additionalPushMultiplier { get; private set; } = 1;

    public event IDamageable.HealHandler OnHealed;
    public event IDamageable.DamageTakenHandler OnDamageTaken;
    public event IDamageable.DeathHandler OnDeath;
    public event IDamageable.ReviveHandler OnRevive;
    public void Heal(float amount) { }
    public void TakeDamage(float amount, PlayerRef attacker) { }
    public void Revive() { }
    public void Die() { }
}
