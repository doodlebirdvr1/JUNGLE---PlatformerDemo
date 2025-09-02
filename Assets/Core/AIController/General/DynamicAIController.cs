using Locomotion;
using System.Collections.Generic;
using DamageSystem;
using Fusion;
using UnityEngine;

namespace AI
{
    /// <summary>
    /// This is the class for DynamicAIController that moves.
    /// </summary>
    public class DynamicAIController : AIController
    {
        [Header("Dynamic")]
        public AILocomotion locomotion;

        public List<Transform> waypoints = new List<Transform>();
        [SerializeField]
        private Effect _smokeParticles;

        public bool isStaggered { get; private set; }
        [HideInInspector]
        public float staggerStartTime = 0f;
        private float minStaggerDuration = 1.5f;
        private Vector3 _startPosition;
        private float _lastHitTime;

        private void Awake()
        {
            _startPosition = transform.position;
        }

        public override void Initialize(Vector3 position, bool fromRevive = false)
        {
            base.Initialize(position, fromRevive);
            _lastHitTime = Runner.SimulationTime;

            locomotion.UpdateSettings(aiData.stoppingDistance);

            if (!fromRevive)
            {
                locomotion.Stop();
            }

            _behaviorTreeBuilder.BuildAndRun();
            OnInitialized();
        }

        public override void Start()
        {
            base.Start();
            if (_baseNPCBehaviour == null)
            {
                Debug.LogError("BaseNPCBehaviour is null");
                return;
            }

            OnHitsChangedRender += Damageable_OnHitsChangedRender;
            OnRevive += Damageable_OnRevive;
            OnDeath += Damageable_OnDeath;
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            OnHitsChangedRender -= Damageable_OnHitsChangedRender;
            OnRevive -= Damageable_OnRevive;
            OnDeath -= Damageable_OnDeath;
        }

        private void Damageable_OnHitsChangedRender(float amount)
        {
            if (Time.time < _lastDamageTakenTime + characterData.hitCooldown)
                return;

            _lastHitTime = Runner.SimulationTime;
            _baseNPCBehaviour.PlayHitParticles();
            Stagger();
        }

        protected void Stagger()
        {
            if (isStaggered)
                return;

            isStaggered = true;
            staggerStartTime = Time.time;
            if (health > 0)
                locomotion.Stagger();
        }

        public void Unstagger()
        {
            isStaggered = false;
            locomotion.Unstagger();
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            if (!HasStateAuthority)
                return;

            if (Runner.SimulationTime - _lastHitTime > aiData.teleportTimeThreshold)
            {
                float distance = Vector3.Distance(transform.position, _startPosition);

                if (distance > aiData.teleportDistanceThreshold)
                {
                    TeleportToStart();
                }
            }
        }

        private void TeleportToStart()
        {
            Vector3 fromPosition = transform.position;
            Vector3 toPosition = _startPosition;

            transform.position = toPosition;
            locomotion.Warp(toPosition);
            RPC_ShowTeleportVFX(fromPosition, toPosition);
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_ShowTeleportVFX(Vector3 fromPos, Vector3 toPos)
        {
            if (_smokeParticles != null)
            {
                EffectPool.Instance?.PlayEffect(_smokeParticles, fromPos);
                EffectPool.Instance?.PlayEffect(_smokeParticles, toPos);
            }
        }

        private void Damageable_OnRevive()
        {
            RPC_ReviveVisuals();
            isStaggered = false;
            Initialize(_startPosition, true);
            locomotion.Warp(_startPosition, true);
            state = State.Idle;
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_ReviveVisuals()
        {
            NPCManager.Instance?.UnregisterNPCDeath(this);
            EffectPool.Instance?.PlayEffect(_smokeParticles, _startPosition);
            gameObject.SetActive(true);
            _baseNPCBehaviour.ShowName();
        }

        private void Damageable_OnDeath(IDamageable damageable)
        {
            locomotion.OnDeath();
        }
    }
}