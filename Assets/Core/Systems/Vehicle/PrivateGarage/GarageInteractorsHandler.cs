using Inventories;
using PlayerServices;
using PlayerServices.Players;
using Property;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vehicle;

public class GarageInteractorsHandler : MonoBehaviour
{
    [SerializeField]
    private PrivateCarData _carData;
    public PrivateCarData CarData => _carData;

    [SerializeField]
    private PrivateGarage _privateGarage;

    [SerializeField]
    private PurchaseInteractable _purchaseCar;
    [SerializeField]
    private PurchaseInteractable _spawnCar;
    [SerializeField]
    private PurchaseInteractable _repairCar;

    private bool _carOwned;

    public bool CarOwned => _carOwned;
    [SerializeField]
    private PlayerInventoryComponent _playerInventoryComponent;

    private PlayerControllable _playerControllable;

    private PrivateCarController _carController;

    private void Start()
    {
        DisableInteractions();
        _playerInventoryComponent.ExecuteOrSubscribeToOnInitialize(OnInventoryReady);
    }
    private void OnDisable()
    {
        _privateGarage.OnAvailabilityChange -= GarageAvailable;
        if (_carController != null)
        {
            _carController.OnCarSetOnFire -= CarSetOnfire;
        }
    }

    private void OnInventoryReady()
    {
        _carOwned = _playerInventoryComponent.inventory.HasItem(_carData);
        _privateGarage.OnAvailabilityChange += GarageAvailable;
        EnableInteractions();
    }

    private void GarageAvailable(bool availabe)
    {
        if (availabe)
        {
            EnableInteractions();
            return;
        }

        DisableInteractions();
    }
    private void DisableInteractions()
    {
        _purchaseCar.Deactivate();
        _spawnCar.Deactivate();
        _repairCar.Deactivate();
    }
    private void EnableInteractions()
    {

        if (!_privateGarage.IsAvailable()) return;

        if (_carOwned)
        {
            if (GetCarHp() > 0)
            {
                _spawnCar.Activate();
                return;
            }
            _repairCar.Activate();
            return;
        }
        _purchaseCar.Activate();
    }

    public float GetCarHp()
    {
        return CarHealthSaveManager.Load(_carData.CarType, _carData.Car.HealthPoint);
    }


    public bool IsAvailable()
    {
        return _privateGarage.IsAvailable();
    }

    public void SavePurchaseCar(PlayerControllable playerControllable)
    {
        _playerControllable = playerControllable;
        if (!_playerInventoryComponent.IsReady)
        {
            OnSavePurchaseFail();
            return;
        }
        _playerInventoryComponent.inventory.AddUserItem(_carData, OnFailure: OnSavePurchaseFail);
        _carOwned = true;
    }
    private void OnSavePurchaseFail()
    {
        _playerControllable.playerEconomy.AddMoney(_carData.Price);
        _carOwned = false;
    }
    public void SpawnCar()
    {
        if (!IsAvailable()) return;
        if (_carController != null)
        {
            _carController.OnCarSetOnFire -= CarSetOnfire;
            _carController.DestroyCar();
        }

        _carController = _privateGarage.SpawnCar(CarData);

        if (_carController != null)
        {
            _carController.OnCarSetOnFire += CarSetOnfire;

            string playerName = LocalPlayerData.PlayerName != null ? LocalPlayerData.PlayerName : "Owner";
            _carController.SetPlayerName(playerName);
        }
    }

    private void CarSetOnfire()
    {
        DisableInteractions();
        EnableInteractions();
    }
}