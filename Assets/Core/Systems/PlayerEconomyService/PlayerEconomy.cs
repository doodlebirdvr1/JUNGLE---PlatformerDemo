using UnityEngine;
using Fusion;
using System;
using System.Linq;
using PlayerServices;
using Inventories;

public class PlayerEconomy : ValidableNetworkBehaviour
{
    [Networked, OnChangedRender(nameof(MoneyChanged))]
    public float Money { get; set; }

    [SerializeField]
    private float startingMoney = 10f;
    [SerializeField]
    private PlayerInventoryComponent _playerInventoryComponent;
    public delegate void MoneyChangeHandler(float money);
    public event MoneyChangeHandler OnMoneyChanged;
    [SerializeField]
    [Tooltip("minimum value change for transactions in order to save on playfab")]
    private int _minTransactionValueChange = 500;
    [SerializeField]
    private Currency _cashCurrency;
    [SerializeField]
    private Currency _bankCurrency;

    private float _transactionValueChange = 0;
    private PlayfabService _playfabService;

    public override void Spawned()
    {
        base.Spawned();


        _playerInventoryComponent.ExecuteOrSubscribeToOnInitialize(OnInventoryReady);
    }

    private void OnInventoryReady()
    {
        _playerInventoryComponent.inventory.TryGetCurrencyAmount(_cashCurrency, out int amount);
        _playerInventoryComponent.inventory.TryGetCurrencyAmount(_bankCurrency, out int bankMoney);

        if (HasStateAuthority && isValid)
        {
            if (amount + bankMoney == 0)
            {
                amount = (int)startingMoney;
            }
            else
            {
                //offsetting original setup
                _transactionValueChange -= amount;
            }
            Money = amount;
        }
    }

    public bool CanAfford(float amount)
    {
        return Money >= amount;
    }

    public void AddMoney(float amount)
    {
        if (!HasStateAuthority) return;
        Money += amount;
    }

    public void DeductMoney(float amount)
    {
        if (!HasStateAuthority) return;
        Money -= amount;
    }

    public void SellProduct(float price)
    {
        if (!HasStateAuthority) return;
        AddMoney(price);
    }

    public void LosePercent(float value)
    {
        RPC_LosePercent(value);
    }

    public void MultiplyBy(float value)
    {
        RPC_MultiplyBy(value);
    }

    [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
    private void RPC_LosePercent(float value)
    {
        Money -= Mathf.Round(Money * value);
    }

    [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
    private void RPC_MultiplyBy(float value)
    {
        Money = Mathf.Round(Money * value);
    }

    private void MoneyChanged(NetworkBehaviourBuffer previous)
    {
        if (HasStateAuthority)
        {
            float previousValue = GetPropertyReader<float>(nameof(Money)).Read(previous);
            UpdateTransactionSum(previousValue);
        }

        OnMoneyChanged?.Invoke(Money);
        Debug.Log($"Money changed to: {Money}");
    }

    private void UpdateTransactionSum(float previousValue)
    {
        _transactionValueChange += Money - previousValue;
        float absValue = Mathf.Abs(_transactionValueChange);

        if (_playfabService != null && absValue > _minTransactionValueChange)
        {
            if (_transactionValueChange > 0)
            {
                _playerInventoryComponent.inventory.AddUserItem(_cashCurrency, Mathf.FloorToInt(_transactionValueChange));
            }
            else
            {
                _playerInventoryComponent.inventory.RemoveUserItem(_cashCurrency, Mathf.FloorToInt(absValue));
            }

            _transactionValueChange = 0;
        }
    }
}