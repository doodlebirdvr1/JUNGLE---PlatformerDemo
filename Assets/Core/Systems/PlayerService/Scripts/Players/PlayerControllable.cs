using System.Collections;
using AI;
using AI.Weapons;
using Core.Networking;
using DamageSystem;
using Fusion;
using Interactions;
using Interactions.Detectors;
using System.Collections.Generic;
using Core.Systems.CosmeticSystem;
using Teleportation;
using Unity.XR.CoreUtils;
using UnityEngine;
using WantedSystem;

namespace PlayerServices.Players
{
    public class PlayerControllable : Character, ITeleportable, IWanted, IPoliceTarget
    {
        [HideInInspector]
        public PlayerController controller;
        public List<Grabber> handGrabbers = new List<Grabber>();
        [SerializeField]
        private List<InteractiveButtonInteractor> _buttonInteractors = new List<InteractiveButtonInteractor>();
        public NetworkRig networkRig;
        public PlayerEconomy playerEconomy;
        private PlayerService _playerService;
        public NetworkPlayerDataHandler _networkPlayerData;
        public NetworkedCosmeticData networkCosmeticData;

        public ITeleportationHandler teleportationHandler { get; protected set; }
        public virtual bool IsLocalNetworkRig => Object && Object.HasStateAuthority;

        [Networked, OnChangedRender(nameof(State_OnChangedRender))]
        public PlayerState state { get; protected set; }

        [SerializeField]
        private WantedData _wantedData;
        [SerializeField]
        private WantedUpdateHandler _updateHandler;
        private bool _predictedCatch = false;

        [SerializeField]
        private float _maxDisplacementSpeed = 5;
        public int meterLevel => _wantedData.meterLevel;

        public IWantedUpdateHandler wantedUpdateHandler => _updateHandler;
        [SerializeField]
        private PlayerAuthPoliceShootingHandler _policeShootingHandler;
        public List<UnityEngine.Behaviour> componentsToDisable = new List<UnityEngine.Behaviour>();

        public delegate void PlayerStateChangedHandler(PlayerState state);
        public event PlayerStateChangedHandler OnStateChanged;
        [SerializeField]
        [Tooltip("Only one layer should be selected")]
        private LayerMask _localNetworkPlayerMask;
        [SerializeField]
        [Tooltip("Only one layer should be selected")]
        private LayerMask _invisibleMask;

        [Header("Visuals")]
        public GameObject bodyVisual;
        public GameObject facesVisual;
        public GameObject armsVisual;



        public override void Spawned()
        {
            base.Spawned();


            if (IsLocalNetworkRig)
            {
                InitializeForLocalPlayer();
            }
            else
            {
                //Disable some objects for the networked player since we only need them locally
                DisableForLocalNetworkPlayers();
            }

            if (GameServiceManager.TryGetService(out _playerService, OnLocalPlayerServiceReady))
            {
                OnLocalPlayerServiceReady(_playerService);
            }
        }
        private void InitializeForLocalPlayer()
        {
            state = PlayerState.Free;
            foreach (InteractiveButtonInteractor interactiveButtonInteractor in _buttonInteractors)
            {
                interactiveButtonInteractor.Initialize();
            }
            SetLayersForLocalNetworkPlayer();
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            if (_playerService != null)
            {
                _playerService.UnregisterPlayerControllable(this);
            }

            base.Despawned(runner, hasState);
        }

        public void OnLocalPlayerServiceReady(IService playerService)
        {
            _playerService = playerService as PlayerService;

            if (HasStateAuthority)
            {
                _playerService.TryGetLocalPlayerController(out controller);
                rigidBody = controller.rigidbody;
                teleportationHandler = controller.teleportationHandler;

                // Set the player name
                if (_networkPlayerData != null)
                {
                    _networkPlayerData.RPC_SetPlayerName(LocalPlayerData.PlayerName);
                }
            }

            _playerService.RegisterPlayerControllable(this);



        }

        public void CatchPlayer(PlayerScreenID playerScreenID, Vector3 sendToPosition, float multiplier)
        {
            //block on master client to avoid catching by a different AI before RTT (AI controller)
            if (_predictedCatch)
            {
                return;
            }

            // Start send catch info to client
            RPC_StartBustedSequence(playerScreenID, sendToPosition, multiplier);
            _predictedCatch = true;
        }


        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_StartBustedSequence(PlayerScreenID playerScreenID, Vector3 sendToPosition, float multiplier)
        {
            // Start the busted sequence with teleportation
            if (controller != null && controller.playerScreenController != null)
            {
                controller.CatchPlayer(sendToPosition, multiplier);
            }

            UpdateState(PlayerState.Caught);
            wantedUpdateHandler.ResetMeter();
            playerEconomy.LosePercent(multiplier);
        }

        public void Teleport(Vector3 position)
        {
            RPC_Teleport(position);
        }

        public void UpdateState(PlayerState state)
        {
            RPC_UpdateState(state);
        }

        public void EnableControls()
        {
            if (state != PlayerState.Caught)
            {
                FreePlayer();
            }
        }
        public void FreePlayer()
        {
            state = PlayerState.Free;
        }

        private void DisableForLocalNetworkPlayers()
        {
            foreach (var behaviour in componentsToDisable)
            {
                behaviour.gameObject.SetActive(false);
            }
        }

        private void SetLayersForLocalNetworkPlayer()
        {
            //Setting the layers
            gameObject.layer = _localNetworkPlayerMask.GetFirstLayerIndex();

            //Setting invisible layers so that the player does not see its own mesh
            bodyVisual.layer = _invisibleMask.GetFirstLayerIndex();
            facesVisual.layer = _invisibleMask.GetFirstLayerIndex();
        }

        #region IPoliceTarget

        public void Slow(float multiplier, float slowDuration)
        {
            RPC_UpdateSpeedMultiplier(multiplier, slowDuration);
        }

        public void DisableControls(float duration)
        {
            RPC_DisableControls(duration);
        }

        public void ShootYourself(Vector3 position, float speed, float range, float duration, int layerMask)
        {
            _policeShootingHandler.ShootYourself(position, speed, range, duration, layerMask);
        }

        #endregion

        #region RPCs

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_UpdateState(PlayerState playerState)
        {
            state = playerState;
        }


        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_Teleport(Vector3 position)
        {
            if (teleportationHandler != null)
            {
                teleportationHandler.DelayedTeleport(3, position, FreePlayer);
            }
        }


        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_UpdateSpeedMultiplier(float multiplier, float duration)
        {
            controller.speedMultiplicationHandler.ApplySpeedMultiplier(multiplier, duration);
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_DisableControls(float duration)
        {
            controller.speedMultiplicationHandler.DisableMovement(duration, EnableControls);
            if (state != PlayerState.Caught)
            {
                state = PlayerState.Tased;
            }
        }

        #endregion

        #region IWanted

        public void UpdateWantedValue(int meterLevelChange)
        {
            if (Object.HasInputAuthority)
            {
                wantedUpdateHandler.UpdateMeter(meterLevelChange);
            }
            else
            {
                RPC_UpdateWantedValue(meterLevelChange);
            }
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_UpdateWantedValue(int meterLevelChange)
        {
            wantedUpdateHandler.UpdateMeter(meterLevelChange);
        }

        public void UpdateWantedValueTimed(int meterLevelChange, float wantedTime)
        {
            if (Object.HasInputAuthority)
            {
                wantedUpdateHandler.UpdateMeterTimed(meterLevelChange, wantedTime);
            }
            else
            {
                RPC_UpdateWantedValueTimed(meterLevelChange, wantedTime);
            }
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_UpdateWantedValueTimed(int meterLevelChange, float wantedTime)
        {
            wantedUpdateHandler.UpdateMeterTimed(meterLevelChange, wantedTime);
        }

        public void UpdateMeterInSeconds(int value, float timer)
        {
            if (Object.HasInputAuthority)
            {
                wantedUpdateHandler.UpdateMeterInSeconds(value, timer);
            }
            else
            {
                RPC_UpdateWantedValueInSeconds(value, timer);
            }
        }

        private void RPC_UpdateWantedValueInSeconds(int value, float timer)
        {
            wantedUpdateHandler.UpdateMeterInSeconds(value, timer);
        }

        #endregion

        #region IDetectable

        public override bool IsValid()
        {
            return base.IsValid() && state != PlayerState.Caught;
        }

        #endregion

        #region IPushable

        public override void Impulse(Vector3 force)
        {
            force = Vector3.ClampMagnitude(force, _maxDisplacementSpeed);

            if (!Object.HasStateAuthority)
            {
                RPC_Impulse(force);
            }
            else
            {
                controller.locomotion.ApplyImpulse(force);
            }
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        protected override void RPC_Impulse(Vector3 force)
        {
            controller.locomotion.ApplyImpulse(force);
        }

        #endregion

        #region Callbacks

        private void State_OnChangedRender()
        {
            OnStateChanged?.Invoke(state);

            //clear the user on master client (AI controller)
            if (state == PlayerState.Free)
            {
                _predictedCatch = false;
            }
        }

        #endregion

        #region Admin Commands

        public void KickPlayer()
        {
            RPC_KickPlayers();
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_KickPlayers()
        {
            Debug.Log("Kick Player triggered");
            Runner.Shutdown();
            Application.Quit();
        }

        #endregion
    }
}