using Core.Systems.OculusServices;
using Interactions;
using PlayerServices;
using PlayFab.EconomyModels;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Inventories.IInventory;

namespace Inventories
{
    public class PlayfabInventory : IInventory, IHasItemDatabase
    {
        public const string CURRENCY_TYPE = "currency";
        public const string CATALOG_TYPE = "catalogItem";


        private Dictionary<string, int> _currencies = new Dictionary<string, int>();
        private Dictionary<string, int> _items { get; set; } = new Dictionary<string, int>();
        public IReadOnlyDictionary<string, int> items { get; set; }

        public event InitalizationHandler OnInitalize;
        public event InitalizationHandler OnDispose;

        public bool isInitialized { get; private set; } = false;

        private PlayfabService _playfabService;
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
            _itemDatabase.Initialize();

            if (GameServiceManager.TryGetService(out _playfabService, OnServiceFound))
            {
                OnServiceFound(_playfabService);
            }
        }

        public void Dispose()
        {
            OnDispose?.Invoke();
            isInitialized = false;
            _playfabService = null;
            _items = null;
            _itemDatabase = null;
        }

        public void Initalize(ItemDatabase itemDatabase)
        {
            _itemDatabase = itemDatabase;
            Initialize();
        }

        private void OnServiceFound(IService service)
        {

            if (service is PlayfabService playfabService)
            {
                _playfabService = playfabService;
                _playfabService.GetUserInventory(() =>
                {
                    FillInventory(_playfabService.items);
                });

            }
        }

        private void FillInventory(List<InventoryItem> inventoryItems)
        {
            foreach (InventoryItem item in inventoryItems)
            {
                switch (item.Type)
                {
                    case CURRENCY_TYPE:
                        {
                            _currencies.Add(item.Id + item.StackId, (int)item.Amount);
                            break;
                        }

                    case CATALOG_TYPE:
                        {
                            //don't add items with amount of 0
                            if (item.Amount == 0)
                            {
                                continue;
                            }

                            if (_itemDatabase.TryGetItem(item.Id + item.StackId, out IInventoryItem inventoryItem))
                            {
                                _items.Add(item.Id + item.StackId, (int)item.Amount);
                            }

                            break;
                        }
                }
            }

            FirstTimePlayerSetup();

            isInitialized = true;
            OnInitalize?.Invoke();
        }

        /// <summary>
        /// Adds item by reference, immediately removed from local references even if the call fails
        /// </summary>
        /// <param name="item">Item </param>
        /// <param name="amount">amount to add</param>
        public void AddUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null)
        {
            UpdateItemToLocalData(item.id, amount, item.stackId);
            _playfabService.AddUserItem(item.id, amount, item.stackId, OnSuccess, OnFailure);
        }

        /// <summary>
        /// Remove item by reference, immediately removed from local references even if the call fails
        /// </summary>
        /// <param name="item">Item reference</param>
        /// <param name="amount">amount to remove</param>
        public void RemoveUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null)
        {
            //guard against requests that exceed max amount which wouldn't go through
            if (_currencies.TryGetValue(item.id + item.stackId, out int currentAvailable) && currentAvailable < amount)
            {
                amount = currentAvailable;
            }

            UpdateItemToLocalData(item.id, -amount, item.stackId);
            _playfabService.RemoveUserItem(item.id, amount, item.stackId, OnSuccess, OnFailure);
        }

        /// <summary>
        /// allow adding additional properties to an itemm
        /// </summary>
        /// <param name="item">Item</param>
        /// <param name="displayProperty">dictionary of informmation</param>
        public void UpdateUserItem(IInventoryItem item, Dictionary<string, string> displayProperty = null, Action OnSuccess = null, Action OnFailure = null)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// keeping local data up to date
        /// </summary>
        private void UpdateItemToLocalData(string itemId, int amount, string stackId)
        {
            if (_currencies.TryGetValue(itemId + stackId, out int currency))
            {
                _currencies[itemId + stackId] = Mathf.Max(0, currency + amount);
                return;
            }

            if (_items.ContainsKey(itemId + stackId))
            {
                _items[itemId + stackId] += amount;

                //remove items of 0 amount
                if (_items[itemId + stackId] <= 0)
                {
                    _items.Remove(itemId + stackId);
                }
            }
            else
            {
                _items.Add(itemId + stackId, amount);
            }
        }

        /// <summary>
        /// Check if the player has this specific <see cref="IInventoryItem"/>
        /// </summary>
        /// <param name="item">in game <see cref="IInventoryItem"/> item </param>
        /// <returns>true if is present</returns>
        public bool HasItem(IInventoryItem item)
        {
            return _items.ContainsKey(item.id + item.stackId);
        }

        /// <summary>
        /// Get all user inventory
        /// </summary>
        /// <param name="items">items are the keys and amount is the value</param>
        /// <returns>true if item is available</returns>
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

        /// <summary>
        /// Get currency if it exists 
        /// </summary>
        /// <param name="currency">item reference</param>
        /// <param name="amount">the amount</param>
        /// <returns>currency is Present</returns>
        public bool TryGetCurrencyAmount(IInventoryItem currency, out int amount)
        {
            if (_currencies.TryGetValue(currency.id + currency.stackId, out int inventoryItem))
            {
                amount = inventoryItem;
                return true;
            }

            amount = 0;
            return false;
        }

        #region Additional Setup

        private void FirstTimePlayerSetup()
        {
            //player doesn't have currencies in inventory originally
            if (_itemDatabase.TryGetCurrencies(out List<Currency> currencies))
            {
                foreach (Currency currency in currencies)
                {
                    if (!_currencies.ContainsKey(currency.id + currency.stackId))
                    {
                        _currencies.Add(currency.id + currency.stackId, 0);
                    }
                }
            }
        }

        #endregion
    }
}