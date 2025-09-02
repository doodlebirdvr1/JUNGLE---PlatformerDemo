using UnityEngine;

public class BuyerNPCBehaviour : BaseNPCBehaviour
{
    public BuyerNPCData buyerNPCData => npcData as BuyerNPCData;
    
    public override void Start()
    {
        base.Start();
        if (buyerNPCData == null)
        {
            Debug.LogError($"[{nameof(BuyerNPCBehaviour)}] NPCData {nameof(npcData)} is not of type {nameof(BuyerNPCData)}");
        }
    }
}