using Inventories;
using PlayerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vehicle
{
    [CreateAssetMenu(fileName = "PrivateCarData", menuName = "Car/PrivateCarData")]
    public class PrivateCarData : ScriptableObject, IInventoryItem
    {
        [field: SerializeField]
        public string id { get; private set; }
        [field: SerializeField]
        public string stackId { get; private set; } = "default";
        [SerializeField]
        private CarType _carType;
        public CarType CarType => _carType;

        [SerializeField]
        private PrivateCarController _car;
        public PrivateCarController Car => _car;

        [SerializeField]
        private float _price;
        public float Price => _price;

        [SerializeField]
        private float _fullRepairCost;

        public float FullRepairCost => _fullRepairCost;
    }
}