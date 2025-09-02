
using UnityEngine;
using Property;
using System;
using Fusion;
using PlayerServices.Players;

namespace Vehicle
{
    public class CarPurchasable : MonoBehaviour, IPurchasable
    {
        [SerializeField]
        private GarageInteractorsHandler _garageInteractorsHandler;
        public float Price => _garageInteractorsHandler.CarData.Price;

        public event Action<float> OnPriceChange;

        public bool IsPurchasable()
        {
            return !_garageInteractorsHandler.CarOwned && _garageInteractorsHandler.IsAvailable();
        }

        public void Purchase(PlayerRef playerRef, PlayerControllable playerControllable)
        {
            _garageInteractorsHandler.SavePurchaseCar(playerControllable);
            _garageInteractorsHandler.SpawnCar();
        }
    }
}