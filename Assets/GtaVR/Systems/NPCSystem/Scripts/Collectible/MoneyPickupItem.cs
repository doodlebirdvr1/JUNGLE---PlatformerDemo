using Fusion;
using UnityEngine;

public class MoneyPickupItem : ValidableNetworkBehaviour, ICollectible
{
    [field: SerializeField]
    public NetworkObject NetworkObject { get; private set; }

    public MoneyPickupItemData data;

    [Networked]
    private int amount { get; set; }

    private bool isCollectible = false;

    public override void Spawned()
    {
        base.Spawned();
        StartCoroutine(DelayedEnableCollectible());
    }

    public void SetValue(int value)
    {
        amount = value;
    }

    public void Collect(NetworkObject collector)
    {
        if (!collector.HasStateAuthority || !isCollectible || !isValid)
            return;

        if (GameServiceManager.TryGetService<PlayerEconomyService>(out var playerEconomyService))
        {
            int actualValue = amount > 0 ? amount : data.GetRandomValue();
            playerEconomyService.GetLocalPlayerEconomy().AddMoney(actualValue);

            if (SFXPlayer.Instance != null)
                SFXPlayer.Instance.Play2D(data.pickupSound);
        }

        Despawn();
    }


    private void Despawn()
    {
        if (Object.HasStateAuthority)
        {
            Runner.Despawn(Object);
        }
        else
        {
            RPC_RequestDespawn();
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestDespawn()
    {
        Runner.Despawn(Object);
    }

    public bool IsValid()
    {
        return isCollectible;
    }

    private System.Collections.IEnumerator DelayedEnableCollectible()
    {
        yield return new WaitForSeconds(data.timeBeforePickup);
        isCollectible = true;
    }
}