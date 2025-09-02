using UnityEngine;
using Fusion;

public class PlayerEconomyService : MonoBehaviour, IService
{
    private PlayerEconomy _localPlayerEconomy;
    private NetworkRunner _runner;

    private void Awake()
    {
        GameServiceManager.RegisterService(this);
    }

    private void Start()
    {
        _runner = FindObjectOfType<NetworkRunner>();
        if (_runner == null)
        {
            Debug.LogError("NetworkRunner not found in scene!");
            return;
        }
    }

    public PlayerEconomy GetLocalPlayerEconomy()
    {
        if (_localPlayerEconomy == null)
        {
            var localPlayer = _runner.GetPlayerObject(_runner.LocalPlayer);
            if (localPlayer != null)
            {
                _localPlayerEconomy = localPlayer.transform.GetChild(0).GetComponent<PlayerEconomy>();
            }
        }
        return _localPlayerEconomy;
    }

    public bool CanAfford(float amount)
    {
        var economy = GetLocalPlayerEconomy();
        return economy != null && economy.CanAfford(amount);
    }

    public void AddMoney(float amount)
    {
        var economy = GetLocalPlayerEconomy();
        if (economy != null)
        {
            economy.AddMoney(amount);
        }
    }

    public void DeductMoney(float amount)
    {
        var economy = GetLocalPlayerEconomy();
        if (economy != null)
        {
            economy.DeductMoney(amount);
        }
    }

    public float GetCurrentMoney()
    {
        var economy = GetLocalPlayerEconomy();
        return economy != null ? economy.Money : 0f;
    }
}