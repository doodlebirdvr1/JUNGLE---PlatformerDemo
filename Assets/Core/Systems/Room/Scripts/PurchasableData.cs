using Inventories;
using PlayerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Property
{
    [CreateAssetMenu(fileName = nameof(PurchasableData), menuName = nameof(Property) + "/" + nameof(PurchasableData))]
    public class PurchasableData : ScriptableObject, IInventoryItem
    {
        [field: SerializeField]
        public string id { get; private set; }
        [field: SerializeField]
        public string stackId { get; } = "default";
        public int price = 10;
    }
}