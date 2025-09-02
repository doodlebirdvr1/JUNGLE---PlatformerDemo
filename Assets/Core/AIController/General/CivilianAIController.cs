using DamageSystem;
using Fusion;
using UnityEngine;
using GtaVR.Scripts.Utility;
using PlayerServices.Players;

namespace AI
{
    public class CivilianAIController : DynamicAIController, IIllegalTarget
    {
        [Header("Civilian Settings")]
        [SerializeField]
        private NPCPoliceRequestHandler _npcPoliceRequestHandler;
        [SerializeField]
        private Transform _dropPosition;

        CivilianNPCBehaviour civilianNPCBehaviour => _baseNPCBehaviour as CivilianNPCBehaviour;

        public bool IsCallingForHelp => civilianNPCBehaviour.IsCallingForHelp;
        public override void Start()
        {
            base.Start();
            if (civilianNPCBehaviour == null)
            {
                Debug.LogError("CivilianNPCBehaviour is null");
                return;
            }

            _npcPoliceRequestHandler.OnCopCloseDetected += OnCopCloseDetected;
            OnHitsChangedRender += Damageable_OnHitsChangedRender;
            OnDeath += Civilian_OnDeath;
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            _npcPoliceRequestHandler.OnCopCloseDetected -= OnCopCloseDetected;
            OnHitsChangedRender -= Damageable_OnHitsChangedRender;
            OnDeath -= Civilian_OnDeath;
        }

        private void Damageable_OnHitsChangedRender(float amount)
        {
            if (Time.time < _lastDamageTakenTime + characterData.hitCooldown)
                return;
            
            civilianNPCBehaviour.PlayHitParticles();
            Stagger();

            if (HasStateAuthority)
            {
                state = State.CallingForHelp;
                TryDropLoot();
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
            if (health <= 0)
                return;
            
            if (!civilianNPCBehaviour.IsCallingForHelp)
            {
                civilianNPCBehaviour.IsCallingForHelp = true;
                RPC_StartHelpCallSound();
            }

            _npcPoliceRequestHandler.CallNearestPoliceOfficer(_aggressorPlayerRef);
        }
        
        private void TryDropLoot()
        {
            civilianNPCBehaviour.CheckRefillMoney();

            if (civilianNPCBehaviour.CurrentMoney <= 0f)
                return;

            var randomItem = civilianNPCBehaviour.civilianNpcData.GetRandomItem();
            if (randomItem == null || randomItem.prefab == null)
                return;

            int valueToDrop = randomItem.GetRandomValue();
            int finalDropValue = Mathf.Min(valueToDrop, civilianNPCBehaviour.CurrentMoney);

            civilianNPCBehaviour.LoseMoney(finalDropValue);

            var spawnedItem = Runner.Spawn(randomItem.prefab, _dropPosition.position, _dropPosition.rotation);
            TweenUtility.PopOut(spawnedItem.transform, _dropPosition.position);

            if (spawnedItem.TryGetComponent<MoneyPickupItem>(out var moneyPickup))
            {
                moneyPickup.SetValue(finalDropValue);
            }

            _lastDamageTakenTime = Time.time;
        }
        
        private void OnCopCloseDetected()
        {
            civilianNPCBehaviour.IsCallingForHelp = false;
            RPC_StopHelpCallSound();
        }
        
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_StartHelpCallSound()
        {
            civilianNPCBehaviour.StartHelpCallSoundLoop();
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_StopHelpCallSound()
        {
            civilianNPCBehaviour.StopHelpCallSoundLoop();
        }

        public void UpdateWantedValue(PlayerControllable player)
        {
            if (HasStateAuthority)
            {
                _npcPoliceRequestHandler.UpdateWantedValue(player.Object.StateAuthority, 1);
            }
            else
            {
                RPC_RequestWantedUpdate(player.Object.StateAuthority, 1);
            }
        }
        
        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        private void RPC_RequestWantedUpdate(PlayerRef playerRef, int value)
        {
            if (_npcPoliceRequestHandler == null)
                return;

            _npcPoliceRequestHandler.UpdateWantedValue(playerRef, value);
        }
        
        private void Civilian_OnDeath(IDamageable damageable)
        {
            civilianNPCBehaviour.IsCallingForHelp = false;
            civilianNPCBehaviour.HideTexts();
            civilianNPCBehaviour.StopHelpCallSoundLoop();
            _npcPoliceRequestHandler.ResetWantedValues();
        }
    }
}
