using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Civilian NPC Data", menuName = "NPCs/Civilian NPC Data")]
public class CivilianNPCData : BaseNPCData
{
    [Header("Total Money Settings")]
    public int minTotalMoney = 10;
    public int maxTotalMoney = 50;
    public int refillMoneyCooldown = 60;

    [SerializeField]
    private List<DropTableEntry<MoneyPickupItemData>> dropEntries = new List<DropTableEntry<MoneyPickupItemData>>();

    private Dictionary<MoneyPickupItemData, float> _dropDictionary;

    private void BuildDropDictionary()
    {
        _dropDictionary = new Dictionary<MoneyPickupItemData, float>();
        foreach (var entry in dropEntries)
        {
            if (entry.item != null && !_dropDictionary.ContainsKey(entry.item))
            {
                _dropDictionary.Add(entry.item, entry.weight);
            }
        }
    }

    public MoneyPickupItemData GetRandomItem()
    {
        if (_dropDictionary == null || _dropDictionary.Count != dropEntries.Count)
            BuildDropDictionary();

        float totalWeight = 0f;
        foreach (var weight in _dropDictionary.Values)
            totalWeight += weight;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var kvp in _dropDictionary)
        {
            cumulative += kvp.Value;
            if (roll <= cumulative)
                return kvp.Key;
        }

        return null;
    }
}