using AI.Awareness;
using AI.Sensors;
using AI.Weapons;
using DamageSystem;
using Fusion;
using PlayerServices.Players;
using UnityEngine;
using WantedSystem;

namespace AI
{
    /// <summary>
    /// This is the class for StaticAIControllers that doesn't move.
    /// </summary>
    public class CopAIController : DynamicAIController, IIllegalTarget
    {
        [Header("Cop")]
        [SerializeField]
        private RequestSensor _requestSensor;

        [field: SerializeField]
        public PlayerCatchingNet mainWeapon { get; private set; }
        [field: SerializeField]
        public Taser secondaryWeapon { get; private set; }
        [field: SerializeField]
        public CopWantedUpdater copWantedUpdater { get; private set; }
        [field: SerializeField]
        public AwarenessUpdater awarenessUpdater { get; private set; }
        //should probably network for later and probably make a network data class and a callback event
        [field: SerializeField]
        public AwarenessState awarenessState { get; set; }
        [SerializeField]
        private float _memoryRequestHelpSelf = 5;

        public override void Start()
        {
            base.Start();
            OnHitsChangedRender += Damageable_OnHitsChangedRender;
            OnDeath += Cop_OnDeath;
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            OnHitsChangedRender -= Damageable_OnHitsChangedRender;
            OnDeath -= Cop_OnDeath;
        }

        private void Damageable_OnHitsChangedRender(float amount)
        {
            if (Time.time < _lastDamageTakenTime + characterData.hitCooldown)
                return;

            _baseNPCBehaviour.PlayHitParticles();
            Stagger();

            if (HasStateAuthority)
            {
                OnHit();
            }
            else
            {
                RPC_OnHit();
            }
        }

        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        private void RPC_OnHit()
        {
            OnHit();
        }

        private void OnHit()
        {
            RPC_RequestSupport(transform.position, _memoryRequestHelpSelf);
        }

        public override void Initialize(Vector3 position, bool fromRevive = false)
        {
            base.Initialize(position, fromRevive);

            if (mainWeapon != null)
            {
                mainWeapon.Initialize();
            }

            if (secondaryWeapon != null)
            {
                secondaryWeapon.Initialize();
            }

            _behaviorTreeBuilder.BuildAndRun();
            OnInitialized();
        }

        // needs to be a network object to be RPC-ed, better solution to be implemented later (such as giving away auth or syncing a position/ID)
        public void RequestSupport(Vector3 requestPosition, float additionalMemoryLife = 0)
        {
            RPC_RequestSupport(requestPosition, additionalMemoryLife);
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_RequestSupport(Vector3 requestPosition, float additionalMemoryLife = 0)
        {
            _requestSensor.RequestSupport(requestPosition, additionalMemoryLife);
        }

        public void UpdateWantedValue(PlayerControllable player)
        {
            if (characterData is AIData aiData)
            {
                player.UpdateWantedValueTimed(1, aiData.wantedTime);
            }
        }

        public override void FixedUpdateNetwork()
        {
            if (state == State.Catching || state == State.Chasing)
                return;

            base.FixedUpdateNetwork();
        }

        private void Cop_OnDeath(IDamageable damageable)
        {
            _requestSensor.Clear();
            copWantedUpdater.ClearPlayerPursuitDelayed();
        }
    }
}