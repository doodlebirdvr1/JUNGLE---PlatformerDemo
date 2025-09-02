using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ATMConsoleEffectHandler : MonoBehaviour
{
    [SerializeField]
    private ATMConsole _atmConsole;
    [SerializeField]
    private TextMeshProUGUI _inputValue;
    [SerializeField]
    private TextMeshProUGUI _balanceValue;
    [SerializeField]
    private string _balancePrefix;
    // Start is called before the first frame update
    private void Start()
    {
        _atmConsole.OnInputChanged += ATMConsole_OnValueChanged;
        _atmConsole.OnBalanceValueChanged += ATMConsole_OnBalanceChanged;
    }

    private void OnDestroy()
    {
        _atmConsole.OnInputChanged -= ATMConsole_OnValueChanged;
        _atmConsole.OnBalanceValueChanged -= ATMConsole_OnBalanceChanged;
    }

    private void ATMConsole_OnValueChanged(string value)
    {
        _inputValue.text = value;
    }

    private void ATMConsole_OnBalanceChanged(string value)
    {
        _balanceValue.text = _balancePrefix + value;
    }
}
