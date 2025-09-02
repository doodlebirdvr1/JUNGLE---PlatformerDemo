using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Store Data", menuName = "Store/Store Data")]
public class StoreData : ScriptableObject
{
    public List<TradableData> tradableData;
}
