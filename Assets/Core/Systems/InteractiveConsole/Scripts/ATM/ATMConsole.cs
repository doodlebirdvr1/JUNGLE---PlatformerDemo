using Inventories;
using PlayerServices;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ATMConsole : InteractiveConsole
{
    [SerializeField]
    private Currency _bankBalance;

    public delegate void ValueChangeHandler(string value);
    public event ValueChangeHandler OnInputChanged;
    public event ValueChangeHandler OnBalanceValueChanged;

    public string _balanceValue;
    public string _inputValue;
    private PlayerService _playerService;
    [SerializeField]
    private PlayerInventoryComponent _playerInventoryComponent;

    protected override void Initialize()
    {
        base.Initialize();
        _playerInventoryComponent.ExecuteOrSubscribeToOnInitialize(UpdateBankValue);
    }

    private void OnServiceFound(IService service)
    {

        if (service is PlayerService playerService)
        {
            _playerService = playerService;
        }

    }

    protected override void HandleInteraction(string id)
    {
        switch (id)
        {
            case ENTER_ID:
                {
                    break;
                }
            case CLEAR_ID:
                {
                    ClearInput();
                    break;
                }
            case WITHDRAW_ID:
                {
                    Withdraw();
                    break;
                }

            case DEPOSIT_ID:
                {
                    Deposit();
                    break;
                }

            case ERASE_ID:
                {
                    Erase();
                    break;
                }

            default:
                {
                    _inputValue += id;
                    OnInputChanged?.Invoke(_inputValue);
                    break;
                }
        }
    }


    private void Erase()
    {
        if (_inputValue.Length == 0)
        {
            return;
        }
        _inputValue = _inputValue.Substring(0, _inputValue.Length - 1);
        OnInputChanged?.Invoke(_inputValue);
    }

    private void Withdraw()
    {
        if (string.IsNullOrEmpty(_inputValue) || _playerService == null || !_playerInventoryComponent.IsReady)
        {
            return;
        }

        if (_playerService.TryGetLocalPlayerControllable(out PlayerControllable controllable))
        {
            float value = 0;
            float.TryParse(_inputValue, out value);
            int currentCurrency = 0;
            _playerInventoryComponent.inventory.TryGetCurrencyAmount(_bankBalance, out currentCurrency);

            if (currentCurrency < value)
            {
                value = currentCurrency;
            }

            controllable.playerEconomy.AddMoney(value);
            _playerInventoryComponent.inventory.RemoveUserItem(_bankBalance, Mathf.FloorToInt(value));
            ClearInput();
            UpdateBankValue();
        }
    }

    private void Deposit()
    {
        if (string.IsNullOrEmpty(_inputValue) || _playerService == null || !_playerInventoryComponent.IsReady)
        {
            return;
        }

        if (_playerService.TryGetLocalPlayerControllable(out PlayerControllable controllable))
        {
            float value = 0;
            float.TryParse(_inputValue, out value);

            if (controllable.playerEconomy.Money < value)
            {
                value = controllable.playerEconomy.Money;
            }

            controllable.playerEconomy.DeductMoney(value);
            _playerInventoryComponent.inventory.AddUserItem(_bankBalance, Mathf.FloorToInt(value));
            ClearInput();
            UpdateBankValue();

        }
    }

    public void UpdateBankValue()
    {
        int currentCurrency = 0;
        _playerInventoryComponent.inventory.TryGetCurrencyAmount(_bankBalance, out currentCurrency);
        _balanceValue = currentCurrency.ToString();
        OnBalanceValueChanged(_balanceValue);
    }

    public void ClearInput()
    {
        _inputValue = "";
        OnInputChanged?.Invoke(_inputValue);
    }
}
