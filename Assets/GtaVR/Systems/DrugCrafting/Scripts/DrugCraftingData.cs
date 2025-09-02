using UnityEngine;
using Fusion;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Drug Crafting/Drug Crafting Data")]
public class DrugCraftingData : ScriptableObject {
    public float growTime;
    public NetworkPrefabRef prefabToSpawn;
    public int amountPerPrefab = 1;
}