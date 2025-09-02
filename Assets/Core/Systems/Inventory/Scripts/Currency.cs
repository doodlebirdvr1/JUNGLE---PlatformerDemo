using Inventories;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerServices
{
    [CreateAssetMenu(fileName = nameof(Currency), menuName = nameof(Inventories) + "/" + nameof(Currency))]

    public class Currency : ScriptableObject, IInventoryItem
    {
        [field: SerializeField]
        public string id { get; set; }
        public string friendlyId;
        [field: SerializeField]
        public string stackId { get; set; } = "default";
    }
}
