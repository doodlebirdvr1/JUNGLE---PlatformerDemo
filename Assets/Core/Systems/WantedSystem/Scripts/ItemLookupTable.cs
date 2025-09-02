using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WantedSystem
{
    [CreateAssetMenu(fileName = nameof(ItemLookupTable), menuName = nameof(WantedSystem) + "/" + nameof(ItemLookupTable))]
    public class ItemLookupTable : ScriptableObject
    {
        public List<ItemLookupData> items = new List<ItemLookupData>();

        public bool TryGetValueDataById(string id, out ItemLookupData data)
        {
            data = items.Find(item => item.item.ItemID == id);
            return data != null;
        }

    }
}