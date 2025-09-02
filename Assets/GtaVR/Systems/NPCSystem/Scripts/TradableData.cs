using UnityEngine;

[CreateAssetMenu(fileName = "New Tradable Data", menuName = "TradableData")]
public class TradableData : ScriptableObject
{
    [Header("Display Info")]
    public string tradableItemName;
    [Header("Seller Representation")]
    public GameObject sellerPrefab;
    
    [Header("World Representation")]
    public GameObject prefab;

    [Header("Economy Settings")]
    public float buyCost;
    public float sellCost;
}