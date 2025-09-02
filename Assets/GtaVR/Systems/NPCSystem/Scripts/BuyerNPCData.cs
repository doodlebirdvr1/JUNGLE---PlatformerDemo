using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New NPC Data", menuName = "NPCs/Buyer NPC Data")]
public class BuyerNPCData : BaseNPCData
{
    [Header("Drug Preferences")]
    public List<DrugPreference> drugPreferences = new List<DrugPreference>();

    public DrugPreference GetDrugPreference(string drugName)
    {
        var match = drugPreferences.Find(p => p.tradableData != null &&
                                              string.Equals(p.tradableData.tradableItemName, drugName, StringComparison.OrdinalIgnoreCase));

        return match;
    }
}

[Serializable]
public class DrugPreference
{
    public TradableData tradableData;
    [Range(0f, 1f)] public float buyChance = 0.5f;
    [Range(0f, 1f)] public float callCopChance = 0.25f;

}