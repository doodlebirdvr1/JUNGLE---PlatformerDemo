using Fusion;
using Interactions;
using UnityEngine;

public class CraftedDrugInteractable : NetworkBehaviour, IInteractable
{
    public NetworkObject networkObject;
    public DrugCraftingTree tree;
    public TradableData drugData;

    public void Interact(GameObject obj)
    {
        if (!obj.TryGetComponent<Grabber>(out var grabber))
            return;

        if (grabber.grabbable != null)
            return;

        if (Object == null || !Object.IsValid)
        {
            Debug.LogWarning("Cannot interact yet — object not initialized");
            return;
        }

        RPC_RequestHarvest();
    }


    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestHarvest()
    {
        if (!tree.AreDrugsReady())
            return;

        tree.OnDrugHarvested(this);
    }
    
    public bool IsValid() => true;
}