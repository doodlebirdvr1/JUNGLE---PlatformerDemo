using Core.Systems.OculusServices;
using PlayerServices;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Inventories.IInventory;

namespace Inventories
{
    /// <summary>
    /// Self managed <see cref="IInventory"/> that updates based on <see cref="OculusIAP"/>
    /// </summary>
    public class OculusInventory : IInventory, IHasItemDatabase
    {
        private Dictionary<string, int> _items { get; set; } = new Dictionary<string, int>();

        public IReadOnlyDictionary<string, int> items => _items;

        public bool isInitialized { get; private set; }

        public event InitalizationHandler OnInitalize;
        public event InitalizationHandler OnDispose;
        private OculusService _oculusService;
        private ItemDatabase _itemDatabase;

        /// <summary>
        /// Will immediately trigger a callback if the inventory is already initialize, otherwise it will register to the <see cref="OnInitalize"/> event
        /// </summary>
        /// <param name="callback">Your callback when inventory is ready</param>
        public void ExecuteOrSubscribeToOnInitialize(InitalizationHandler callback = null)
        {
            if (isInitialized)
            {
                callback?.Invoke();
            }

            if (callback != null)
            {
                OnInitalize += callback;
            }
        }

        public void Initialize()
        {
            if (GameServiceManager.TryGetService(out _oculusService, OnServiceFound))
            {
                OnServiceFound(_oculusService);
            }
        }

        public void Initalize(ItemDatabase itemDatabase)
        {
            _itemDatabase = itemDatabase;
            Initialize();
        }

        public void Dispose()
        {
            OnDispose?.Invoke();
            isInitialized = false;
            _items = null;
        }

        private void OnServiceFound(IService service)
        {
            //Oculus items will be present first
            if (service is OculusService oculusService)
            {
                _oculusService = oculusService;
                _oculusService.store.ExecuteOrSubscribeToOnInitialize(FillWithIAP);
                _oculusService.store.OnPurchaseSuccess += LocalAddItem;
            }
        }

        private void FillWithIAP()
        {
            foreach (string id in _oculusService.store.ownedProducts)
            {
                LocalAddItem(id);
            }
            isInitialized = true;
        }


        public bool HasItem(IInventoryItem item)
        {
            return _items.ContainsKey(item.id);
        }

        public bool TryGetInventory(out Dictionary<IInventoryItem, int> items)
        {
            items = new Dictionary<IInventoryItem, int>();
            foreach (KeyValuePair<string, int> inventoryItem in _items)
            {
                if (_itemDatabase.TryGetItem(inventoryItem.Key, out IInventoryItem item))
                {
                    items.Add(item, inventoryItem.Value);
                }
            }
            return items.Count > 0;
        }

        private void LocalAddItem(string itemId)
        {
            if (_items.ContainsKey(itemId))
            {
                _items[itemId] += 1;
            }
            else
            {
                _items.Add(itemId, 1);
            }
        }

        #region Unsupported

        public void AddUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null)
        {
            throw new NotSupportedException("Oculus Items cannot be manually updated");
        }

        public void RemoveUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null)
        {
            throw new NotSupportedException("Oculus Items cannot be manually updated");
        }

        public void UpdateUserItem(IInventoryItem item, Dictionary<string, string> displayProperty = null, Action OnSuccess = null, Action OnFailure = null)
        {
            throw new NotSupportedException("Oculus Items cannot be updated");
        }

        #endregion
    }
}