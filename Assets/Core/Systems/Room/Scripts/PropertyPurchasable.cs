using Fusion;
using Inventories;
using PlayerServices;
using PlayerServices.Players;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Property
{
    public class PropertyPurchasable : MonoBehaviour, IPurchasable
    {
        [SerializeField]
        private PropertyController _propertyController;
        public virtual float Price => _propertyController.purchasableData.price;
        [SerializeField]
        private PlayerInventoryComponent _playerInventoryComponent;
        private PlayerControllable _playerControllable;

        public event Action<float> OnPriceChange;
        public delegate void PurchaseHandler(PlayerControllable player);
        public event PurchaseHandler OnPurchased;

        public virtual void Start()
        {
            Initialize();
        }

        public virtual void Initialize()
        {

        }


        public bool IsPurchasable()
        {
            return _propertyController.state != PropertyState.Owned;
        }

        public virtual void Purchase(PlayerRef playerRef, PlayerControllable playerControllable)
        {
            _playerControllable = playerControllable;
            //economy should be moved to here instead of interactor
            _playerInventoryComponent.inventory.AddUserItem(_propertyController.purchasableData, 1, null, OnPurchaseFailed);
            SetOwnership(playerRef, playerControllable);
        }

        protected virtual void SetOwnership(PlayerRef playerRef, PlayerControllable playerControllable)
        {
            string playerName = LocalPlayerData.PlayerName != null ? LocalPlayerData.PlayerName : "Owner";
            _propertyController.RPC_SetOwner(playerRef, playerName, playerControllable);
        }

        private void OnPurchaseFailed()
        {
            if (_playerControllable != null)
            {
                _playerControllable.playerEconomy.AddMoney(Price);
            }
        }
    }
}