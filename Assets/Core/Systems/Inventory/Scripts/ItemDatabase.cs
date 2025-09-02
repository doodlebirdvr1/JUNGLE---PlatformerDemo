using Core.Systems.CosmeticSystem;
using PlayerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Inventories
{
    [CreateAssetMenu(fileName = nameof(ItemDatabase), menuName = nameof(Inventories) + "/" + nameof(ItemDatabase))]
    public class ItemDatabase : ScriptableObject
    {
        public List<ScriptableObject> _items = new List<ScriptableObject>();
        private Dictionary<string, IInventoryItem> _itemLookup = new Dictionary<string, IInventoryItem>();
        private Dictionary<string, CosmeticsDataSo> _cosmeticLookup = new Dictionary<string, CosmeticsDataSo>();

        [ContextMenu(nameof(Validate))]
        public void Validate()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (_items[i] is not IInventoryItem playfab)
                {
                    _items.RemoveAt(i);
                }
            }
        }

        public void Initialize()
        {
            GenerateLookup();
        }

        private void GenerateLookup()
        {
            _itemLookup.Clear();
            _cosmeticLookup.Clear();

            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i] is IInventoryItem item && !string.IsNullOrEmpty(item.id))
                {
                    if (item is ScriptableObject itemAsset)
                    {
                        Debug.Log(itemAsset.name);
                    }
                    _itemLookup.Add(item.id + item.stackId, item);
                }

                if (_items[i] is CosmeticsDataSo cosmeticsDataSo)
                {
                    _cosmeticLookup.Add(cosmeticsDataSo.cosmeticsID, cosmeticsDataSo);
                }
            }
        }

        public bool TryGetItem(string id, out IInventoryItem playfabItem)
        {
            return _itemLookup.TryGetValue(id, out playfabItem);
        }

        public bool TryGetCosmetic(string cosmeticId, out CosmeticsDataSo cosmeticsDataSo)
        {
            return _cosmeticLookup.TryGetValue(cosmeticId, out cosmeticsDataSo);
        }

        public bool TryGetCurrencies(out List<Currency> currencies)
        {
            currencies = new List<Currency>();

            foreach (IInventoryItem playfabItem in _itemLookup.Values)
            {
                if (playfabItem is Currency currency)
                {
                    currencies.Add(currency);
                }
            }
            return currencies.Count > 0;
        }
    }
}