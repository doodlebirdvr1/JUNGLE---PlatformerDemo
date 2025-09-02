using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace DeliverySystem
{
    [CreateAssetMenu(fileName = nameof(DeliverableData), menuName = nameof(DeliverySystem) + "/" + nameof(DeliverableData))]
    public class DeliverableData :ScriptableObject
    {
        public float destructionDelay = 2;
        public float deliveryTime = 100;
        [TextArea]
        public string messagePrefix;
    }
}