using Fusion;
using PlayerServices.Players;
using Property;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vehicle
{
    public class DestroyedCarRepairPurchasable : MonoBehaviour, IPurchasable
    {
        [SerializeField]
        private GarageInteractorsHandler _garageInteractorsHandler;

        public float Price => _garageInteractorsHandler.CarData.FullRepairCost;

        public event Action<float> OnPriceChange;

        public bool IsPurchasable()
        {
            return _garageInteractorsHandler.CarOwned && _garageInteractorsHandler.IsAvailable() && _garageInteractorsHandler.GetCarHp() <= 0;
        }

        public void Purchase(PlayerRef playerRef, PlayerControllable playerControllable)
        {
            RepairCar();
            _garageInteractorsHandler.SpawnCar();
        }
        private void RepairCar()
        {
            CarHealthSaveManager.Save(_garageInteractorsHandler.CarData.CarType, _garageInteractorsHandler.CarData.Car.HealthPoint);
        }

    }
}