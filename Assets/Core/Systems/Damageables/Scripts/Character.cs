using Characters;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DamageSystem.IDamageable;

namespace DamageSystem
{
    public class Character : ValidableNetworkBehaviour, IDamageable, IPushable
    {
        public CharacterData characterData;
        [SerializeField]
        protected Rigidbody rigidBody;
        public Faction faction;
        [HideInInspector]
        [Networked, OnChangedRender(nameof(HealthChangedRender))]
        public float health { get; protected set; }
        [Networked, OnChangedRender(nameof(HitsChangedRender))]
        [HideInInspector]
        public int hits { get; protected set; }

        NetworkObject IDamageable.NetworkObject => Object;
        public delegate void HealthChangeHandler(float health);
        public event HealthChangeHandler OnHealthChangedRender;

        public delegate void HitsChangeHandler(float hits);
        public event HitsChangeHandler OnHitsChangedRender;
        public event HealHandler OnHealed;
        public event DamageTakenHandler OnDamageTaken;
        public event DeathHandler OnDeath;
        public event ReviveHandler OnRevive;
        [field: SerializeField]
        public float additionalPushMultiplier { get; private set; } = 1;
        //temporary fix
        [SerializeField]
        private bool _isImmortalObject = false;

        public override void Spawned()
        {
            base.Spawned();
            if (Object.HasStateAuthority)
            {
                health = characterData.maxHealth;
            }
        }

        public virtual void Die()
        {
            if (!Object.HasStateAuthority)
            {
                return;
            }
            OnDeath?.Invoke(this);
        }

        public virtual void Heal(float amount)
        {
            if (!Object.HasStateAuthority)
            {
                return;
            }
            health = Mathf.Min(health + amount, characterData.maxHealth);

            OnHealed?.Invoke(amount);
        }

        public virtual void Impulse(Vector3 force)
        {
            if (Object.HasStateAuthority)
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
            if (rigidBody != null)
            {
                //if health <= 0, the ragdoll takes over
                if (health > 0)
                {
                    rigidBody.isKinematic = false;
                }
                rigidBody.linearVelocity = force * additionalPushMultiplier;
            }
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        protected virtual void RPC_Impulse(Vector3 force)
        {
            ApplyImpulse(force);
        }

        public virtual bool IsValid()
        {
            return isValid && health > 0;
        }

        public virtual void Revive()
        {
            if (!Object.HasStateAuthority)
            {
                return;
            }

            Debug.Log("Revive");
            health = characterData.maxHealth;
            OnRevive?.Invoke();
        }

        public virtual void TakeDamage(float amount, PlayerRef attacker)
        {
            if (!Object.HasStateAuthority)
            {
                RPC_TakeDamage(amount, attacker);
            }
            else
            {
                Internal_TakeDamage(amount, attacker);
            }
        }

        private void Internal_TakeDamage(float amount, PlayerRef attacker)
        {
            health = Mathf.Max(0, health - amount);

            if (health == 0 && !_isImmortalObject)
            {
                Die();
            }

            //Network that player was hit
            hits++;
            OnHitByAttacker(attacker);
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_TakeDamage(float amount, PlayerRef attacker)
        {
            Internal_TakeDamage(amount, attacker);
        }

        protected virtual void OnHitByAttacker(PlayerRef attacker) { }

        private void HealthChangedRender(NetworkBehaviourBuffer previous)
        {
            float previousHealth = GetPropertyReader<float>(nameof(health)).Read(previous);

            if (health > previousHealth)
            {
                OnHealed?.Invoke(health - previousHealth);
            }

            if (health < previousHealth)
            {
                OnDamageTaken?.Invoke(health - previousHealth);
            }

            if (health == 0)
            {
                OnDeath?.Invoke(this);
            }

            OnHealthChangedRender?.Invoke(health);
        }

        private void HitsChangedRender(NetworkBehaviourBuffer previous)
        {
            OnHitsChangedRender?.Invoke(health);
        }
    }
}