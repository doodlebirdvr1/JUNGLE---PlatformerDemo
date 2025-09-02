using Fusion;
using Fusion.Sockets;
using PlayerServices;
using PlayerServices.Players;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace Property
{
    public class PropertyController : NetworkBehaviour
    {
        public PurchasableData purchasableData;

        [SerializeField]
        private DoorController _doorController;
        [SerializeField]
        private PurchaseInteractable _purchaseInteractable;
        [SerializeField]
        private PurchaseInteractable _claimableIntractable;
        [SerializeField]
        private TMP_Text _OwnerNameText;
        [SerializeField]
        private PlayerControllableDetectionHandler _playerControllableDetectionHandler;
        [SerializeField]
        private Transform _teleportationPosition;

        private bool _hasTicket = false;
        [Networked]
        private PlayerRef _owner { get; set; }

        [Networked, OnChangedRender(nameof(SetOwnerName))]
        private string _ownerName { get; set; }
        [Networked]
        public PlayerControllable PlayerControllable { get; set; }

        [Networked, OnChangedRender(nameof(PropertyStateChanged))]
        public PropertyState state { get; set; }
        public delegate void OnPropertyStateChangeHandler(PropertyState state);
        public event OnPropertyStateChangeHandler OnPropertyStateChanged;

        public override void Spawned()
        {
            base.Spawned();

            if (state == PropertyState.Owned)
            {
                SetOwnerName();
            }
        }

        public void EnableClaim()
        {
            _purchaseInteractable.Deactivate();
            _claimableIntractable.Activate();
            _hasTicket = true;
        }

        public void EnablePurchase()
        {
            _purchaseInteractable.Activate();
            _claimableIntractable.Deactivate();
        }

        public void DisableInteractors()
        {
            _purchaseInteractable.Deactivate();
            _claimableIntractable.Deactivate();
        }

        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_SetOwner(PlayerRef playerRef, string playerName, PlayerControllable playerControllable)
        {
            PlayerControllable = playerControllable;
            _owner = playerRef;
            _doorController.ForceOpen();
            _ownerName = playerName;
            state = PropertyState.Owned;
        }

        private void SetOwnerName()
        {
            _OwnerNameText.text = _ownerName;
        }

        public bool IsOwner(PlayerRef playerRef)
        {
            return _owner == playerRef;
        }

        public void ResetProperty(bool hasProperty = false)
        {
            state = PropertyState.Vacant;
            _ownerName = "";
            TeleportPlayers();
            _doorController.ForceClose();

            if (hasProperty)
            {
                return;
            }

            if (_hasTicket)
            {
                EnableClaim();
            }
            else
            {
                EnablePurchase();
            }
        }

        private void TeleportPlayers()
        {
            _playerControllableDetectionHandler.TryDetectAll(out List<PlayerControllable> result);

            foreach (PlayerControllable playerControllable in result)
            {
                playerControllable.Teleport(_teleportationPosition.position);
            }
        }

        private void PropertyStateChanged()
        {
            OnPropertyStateChanged?.Invoke(state);
        }
    }
}