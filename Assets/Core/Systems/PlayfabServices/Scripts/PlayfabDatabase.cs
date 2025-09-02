using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerServices
{
    [CreateAssetMenu(fileName = nameof(PlayfabDatabase), menuName = nameof(PlayfabService) + "/" + nameof(PlayfabDatabase))]
    public class PlayfabDatabase : ScriptableObject
    {
        public List<ScriptableObject> playfabItems = new List<ScriptableObject>();
        private Dictionary<string, IPlayfabItem> _playfabItemsLookup = new Dictionary<string, IPlayfabItem>();

        [ContextMenu(nameof(Validate))]
        public void Validate()
        {
            for (int i = playfabItems.Count - 1; i >= 0; i--)
            {
                if (playfabItems[i] is not IPlayfabItem playfab)
                {
                    playfabItems.RemoveAt(i);
                }
            }
        }

        public void Initialize()
        {
            GenerateLookup();
        }

        private void GenerateLookup()
        {
            _playfabItemsLookup.Clear();

            for (int i = 0; i < playfabItems.Count; i++)
            {
                if (playfabItems[i] is IPlayfabItem item && !string.IsNullOrEmpty(item.playfabID))
                {
                    _playfabItemsLookup.Add(item.playfabID + item.stackId, item);
                }
            }
        }

        public bool TryGetPlayfabItem(string id, out IPlayfabItem playfabItem)
        {
            return _playfabItemsLookup.TryGetValue(id, out playfabItem);
        }

        public bool TryGetCurrencies(out List<Currency> currencies)
        {
            currencies = new List<Currency>();

            foreach (IPlayfabItem playfabItem in _playfabItemsLookup.Values)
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