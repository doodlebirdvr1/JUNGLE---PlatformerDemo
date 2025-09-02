using Interactions;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

namespace DamageSystem
{
    public interface IDamageable : IDetectable
    {
        public NetworkObject NetworkObject { get; }
        //properties
        public float health { get; }
        public int hits { get; }


        //events and callbacks
        public delegate void DamageTakenHandler(float amount);
        public delegate void DeathHandler(IDamageable damageable);
        public delegate void HealHandler(float amount);
        public delegate void ReviveHandler();

        public event HealHandler OnHealed;
        public event DamageTakenHandler OnDamageTaken;
        public event DeathHandler OnDeath;
        public event ReviveHandler OnRevive;

        //methods and functions
        public void Heal(float amount);
        public void TakeDamage(float amount, PlayerRef attacker);
        public void Revive();
        public void Die();
    }
}