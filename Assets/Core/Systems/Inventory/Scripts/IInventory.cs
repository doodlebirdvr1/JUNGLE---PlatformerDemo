using PlayFab.EconomyModels;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Inventories
{
    public interface IInventory
    {
        public bool isInitialized { get; }
        public IReadOnlyDictionary<string, int> items { get; }

        public delegate void InitalizationHandler();
        public event InitalizationHandler OnInitalize;
        public event InitalizationHandler OnDispose;

        /// <summary>
        /// Initialize inventory and setup base
        /// </summary>
        public void Initialize();

        /// <summary>
        /// Subscribe to initialization or execute immediately if already initialized
        /// </summary>
        /// <param name="callback">Callback to execute</param>
        public void ExecuteOrSubscribeToOnInitialize(InitalizationHandler callback = null);
     
        /// <summary>
        /// Clear references and dispose of inventory
        /// </summary>
        public void Dispose();

        /// <summary>
        /// Adds item by reference, immediately removed from local references even if the call fails
        /// </summary>
        /// <param name="item">Item </param>
        /// <param name="amount">amount to add</param>
        public void AddUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null);

        /// <summary>
        /// Remove item by reference, immediately removed from local references even if the call fails
        /// </summary>
        /// <param name="item">Item reference</param>
        /// <param name="amount">amount to remove</param>
        public void RemoveUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null);

        /// <summary>
        /// allow adding additional properties to an item
        /// </summary>
        /// <param name="item">Item</param>
        /// <param name="displayProperty">dictionary of informmation</param>
        public void UpdateUserItem(IInventoryItem item, Dictionary<string, string> displayProperty = null, Action OnSuccess = null, Action OnFailure = null);

        /// <summary>
        /// Check if the player has this specific <see cref="IInventoryItem"/>
        /// </summary>
        /// <param name="item">in game <see cref="IInventoryItem"/> item </param>
        /// <returns>true if is present</returns>
        public bool HasItem(IInventoryItem item);

        /// <summary>
        /// Get all user inventory with reference
        /// </summary>
        /// <param name="items">items are the keys and amount is the value</param>
        /// <returns>true if there's any item available</returns>
        public bool TryGetInventory(out Dictionary<IInventoryItem, int> items);
    }
}