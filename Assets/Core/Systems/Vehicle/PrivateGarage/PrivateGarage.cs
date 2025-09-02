using Fusion;
using PlayerServices;
using PlayerServices.Players;
using System;
using UnityEngine;
using Vehicle;

namespace Property
{
    public class PrivateGarage : NetworkBehaviour
    {

        public CarSellerGarage Garage;

        [SerializeField]
        private Transform _spawnPosition;

        public event Action<bool> OnAvailabilityChange;

        private bool _isBusy;

        private void OnEnable()
        {
            Garage.OnDoorOpenEvent += GarageOpened;
            Garage.OnDoorClosedEvent += GarageClosed;
        }

        private void OnDisable()
        {
            Garage.OnDoorOpenEvent -= GarageOpened;
            Garage.OnDoorClosedEvent -= GarageClosed;
        }

        public bool IsAvailable()
        {
            return Garage.IsValid && !Garage.IsDoorOpen && !_isBusy;
        }

        public override void Spawned()
        {
            base.Spawned();
        }

        public PrivateCarController SpawnCar(PrivateCarData carData)
        {
            if (Garage.IsDoorOpen) return null;

            _isBusy = true;

            GarageOpened();

            PrivateCarController car = Runner.Spawn(carData.Car, _spawnPosition.position, Quaternion.identity);

            Garage.RPC_ActivateGarage();

            return car;
        }


        private void GarageOpened()
        {
            OnAvailabilityChange?.Invoke(false);
        }

        private void GarageClosed()
        {
            _isBusy = false;
            OnAvailabilityChange?.Invoke(true);
        }

    }
}