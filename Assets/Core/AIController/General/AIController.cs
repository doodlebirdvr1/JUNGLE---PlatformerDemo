using System;
using DamageSystem;
using Fusion;
using System.Collections.Generic;
using UnityEngine;
using PlayerServices.Players;

namespace AI
{
    /// <summary>
    /// main class for AI components
    /// </summary>
    public abstract class AIController : Character
    {
        [SerializeField]
        protected AIBehaviorTreeBuilder _behaviorTreeBuilder;
        [SerializeField]
        protected BaseNPCBehaviour _baseNPCBehaviour;
        [SerializeField] 
        private HealthBar _healthBar;
        
        /// <summary>
        /// Players that are nearby enough to the player to receive a callout for example
        /// </summary>
        public HashSet<PlayerController> nearbyPlayers = new HashSet<PlayerController>();
        public bool HasPlayersNearby => nearbyPlayers.Count > 0;
        
        /// <summary>
        /// Players that are close enough to the player to interact
        /// </summary>
        public HashSet<PlayerController> closePlayers = new HashSet<PlayerController>();
        public bool HasPlayersClose => closePlayers.Count > 0;
        public delegate void InitilizationHandler();
        public delegate void StateChangedHandler(State state);

        public event InitilizationHandler OnInitialize;
        public event StateChangedHandler OnStateChanged;
        
        public delegate void NearbyPlayerChangedHandler(PlayerController player);
        public event NearbyPlayerChangedHandler OnNearbyPlayerAdded;
        public event NearbyPlayerChangedHandler OnNearbyPlayerRemoved;
        
        public delegate void ClosePlayerChangedHandler(PlayerController player);
        public event ClosePlayerChangedHandler OnClosePlayerAdded;
        public event ClosePlayerChangedHandler OnClosePlayerRemoved;

        [Networked, OnChangedRender(nameof(State_OnChangedRender))]
        public State state { get; set; }

        protected float _lastDamageTakenTime = Mathf.NegativeInfinity;
        protected PlayerRef _aggressorPlayerRef;

        public AIData aiData => characterData as AIData;
        
        private Vector3 _pendingRagdollForce = Vector3.zero;
        private void SetPendingRagdollForce(Vector3 force) => _pendingRagdollForce = force;
        public Vector3 GetPendingRagdollForce() => _pendingRagdollForce;

        public event Action<State> OnSpawned;

        public override void Spawned()
        {
            base.Spawned();
            
            if (Object.HasStateAuthority)
            {
                Initialize(transform.position);
            }
            
            OnSpawned?.Invoke(state);
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);
        }

        public virtual void Start()
        {
            OnDeath += Damageable_OnDeath;
            OnHealthChangedRender += OnOnHealthChangedRender;
        }

        public virtual void OnDestroy()
        {
            OnDeath -= Damageable_OnDeath;
            OnHealthChangedRender -= OnOnHealthChangedRender;
        }

        public virtual void Initialize(Vector3 position, bool fromRevive = false)
        {
            transform.position = position;
            gameObject.SetActive(true);
           
            if (characterData is AIData aiData)
            {
                health = characterData.maxHealth;
            }
            
            _behaviorTreeBuilder.BuildAndRun();
            if (_healthBar != null)
            {
                _healthBar.gameObject.SetActive(false);
            }
        }

        public void OnInitialized()
        {
            OnInitialize?.Invoke();
        }
        
        public void RegisterNearbyPlayer(PlayerController player)
        {
            nearbyPlayers.Add(player);
            OnNearbyPlayerAdded?.Invoke(player);
        }

        public void UnregisterNearbyPlayer(PlayerController player)
        {
            nearbyPlayers.Remove(player);
            OnNearbyPlayerRemoved?.Invoke(player);
        }
        
        public void RegisterClosePlayer(PlayerController player)
        {
            closePlayers.Add(player);
            OnClosePlayerAdded?.Invoke(player);
        }

        public void UnregisterClosePlayer(PlayerController player)
        {
            closePlayers.Remove(player);
            OnClosePlayerRemoved?.Invoke(player);
        }
        
        ///Test function for networking change
        public void State_OnChangedRender()
        {
            OnStateChanged?.Invoke(state);
        }
        
        protected override void OnHitByAttacker(PlayerRef attacker)
        {
            _aggressorPlayerRef = attacker;
        }
        
        private void Damageable_OnDeath(IDamageable damageable)
        {
            state = State.Dead;
            NPCManager.Instance.RegisterNPCDeath(this, aiData.despawnTime + aiData.respawnTime);
        }

        [Rpc(RpcSources.All, RpcTargets.All)]
        public void RPC_TransmitFinalHitForce(Vector3 force)
        {
            SetPendingRagdollForce(force);
        }
        
        private void OnOnHealthChangedRender(float f)
        {
            if (_healthBar == null) 
                return;
            
            if (health <= 0f)
            {
                _healthBar.gameObject.SetActive(false);
            }
            else
            {
                _healthBar.SetHealth(health, characterData.maxHealth, aiData.healthBarDuration);
            }
        }
    }
}