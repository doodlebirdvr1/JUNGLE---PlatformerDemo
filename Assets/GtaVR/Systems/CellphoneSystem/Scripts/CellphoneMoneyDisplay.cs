using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Fusion;

public class CellphoneMoneyDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    private NetworkRunner runner;
    private PlayerEconomyService _economyService;

    private void Start()
    {
        runner = FindObjectOfType<NetworkRunner>();
        if (runner == null) return;

        // Only find and use PlayerEconomy for the local player
        if (runner.IsServer || runner.IsConnectedToServer)
        {
            if (GameServiceManager.TryGetService(out _economyService))
            {
                var economy = _economyService.GetLocalPlayerEconomy();
                if (economy != null)
                {
                    UpdateMoneyDisplay(economy.Money);
                }
            }
        }
    }

    public void UpdateMoneyDisplay(float amount)
    {
        if (moneyText != null)
        {
            moneyText.text = $"${amount:F2}";
        }
    }
}