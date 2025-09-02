
using UnityEngine;
using Property;
using Fusion;
using PlayerServices.Players;
using System;

namespace Vehicle
{
    public class CarSpawnerPurchasable : MonoBehaviour, IPurchasable
    {
        [SerializeField]
        private GarageInteractorsHandler _garageInteractorsHandler;
        public float Price => 0;

        public event Action<float> OnPriceChange;

        public bool IsPurchasable()
        {
            return _garageInteractorsHandler.CarOwned && _garageInteractorsHandler.IsAvailable();
        }

        public void Purchase(PlayerRef playerRef, PlayerControllable playerControllable)
        {
            _garageInteractorsHandler.SpawnCar();
        }

    }
}