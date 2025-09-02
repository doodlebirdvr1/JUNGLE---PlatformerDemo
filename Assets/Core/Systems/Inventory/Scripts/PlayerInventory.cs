using System;
using System.Collections.Generic;
using static Inventories.IInventory;

namespace Inventories
{
    /// <summary>
    /// Player inventory containing both Oculus and playfab information
    /// </summary>
    public class PlayerInventory : IInventory, IHasItemDatabase
    {
        private List<IInventory> _inventories = new List<IInventory>();

        private PlayfabInventory _playfabInventory;
        private OculusInventory _oculusInventory;

        public bool isInitialized { get; private set; }

        public IReadOnlyDictionary<string, int> items
        {
            get
            {
                Dictionary<string, int> result = new Dictionary<string, int>();

                foreach (IInventory inventory in _inventories)
                {
                    foreach (KeyValuePair<string, int> item in inventory.items)
                    {
                        result.Add(item.Key, item.Value);
                    }
                }
                return result;
            }
        }

        public event InitalizationHandler OnInitalize;
        public event InitalizationHandler OnDispose;

        public void Dispose()
        {
            isInitialized = false;

            foreach (IInventory inventory in _inventories)
            {
                inventory.Dispose();
            }

            _inventories.Clear();
            _playfabInventory = null;
            _oculusInventory = null;
            OnInitalize = null;
        }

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

        public bool HasItem(IInventoryItem item)
        {
            return _playfabInventory.HasItem(item) || _oculusInventory.HasItem(item);
        }

        public void Initalize(ItemDatabase itemDatabase)
        {
            _playfabInventory = new PlayfabInventory();
            _oculusInventory = new OculusInventory();

            _inventories.Add(_playfabInventory);
            _inventories.Add(_oculusInventory);

            foreach (IInventory inventory in _inventories)
            {
                if (inventory is IHasItemDatabase hasDatabase)
                {
                    hasDatabase.Initalize(itemDatabase);
                }
                else
                {
                    inventory.Initialize();
                }
            }

            //we only care to track playfab currently
            _playfabInventory.ExecuteOrSubscribeToOnInitialize(OnAllInventoriesInitialized);
        }

        //If needed we can always wait till all inventories are ready before considering Player Inventory ready
        private void OnAllInventoriesInitialized()
        {
            isInitialized = true;
            OnInitalize?.Invoke();
        }

        public void Initialize()
        {
            throw new NotSupportedException($"Initialize using the {nameof(IHasItemDatabase)} Initilization function");
        }

        public void AddUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null)
        {
            _playfabInventory.AddUserItem(item, amount, OnSuccess, OnFailure);
        }

        public void RemoveUserItem(IInventoryItem item, int amount = 1, Action OnSuccess = null, Action OnFailure = null)
        {
            _playfabInventory.RemoveUserItem(item, amount, OnSuccess, OnFailure);
        }

        public bool TryGetInventory(out Dictionary<IInventoryItem, int> items)
        {
            items = new Dictionary<IInventoryItem, int>();

            foreach (IInventory inventory in _inventories)
            {
                if (inventory.TryGetInventory(out Dictionary<IInventoryItem, int> subInventory))
                {
                    foreach (KeyValuePair<IInventoryItem, int> item in subInventory)
                    {
                        items.Add(item.Key, item.Value);
                    }
                }
            }
            return items.Count > 0;
        }

        public void UpdateUserItem(IInventoryItem item, Dictionary<string, string> displayProperty = null, Action OnSuccess = null, Action OnFailure = null)
        {
            _playfabInventory.UpdateUserItem(item, displayProperty, OnSuccess, OnFailure);
        }

        /// <summary>
        /// Get currency if it exists 
        /// </summary>
        /// <param name="currency">item reference</param>
        /// <param name="amount">the amount</param>
        /// <returns>currency is Present</returns>
        public bool TryGetCurrencyAmount(IInventoryItem currency, out int amount)
        {
            return _playfabInventory.TryGetCurrencyAmount(currency, out amount);
        }
    }
}