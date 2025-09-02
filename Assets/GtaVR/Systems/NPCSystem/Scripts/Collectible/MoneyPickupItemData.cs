using UnityEngine;

[CreateAssetMenu(fileName = "New Money Pickup", menuName = "Pickups/Money Item")]
public class MoneyPickupItemData : ScriptableObject
{
    [Header("Visual Representation")]
    public GameObject prefab;
    
    [Header("Audio Settings")]
    public AudioClip pickupSound;

    [Header("Money Value Range")]
    public int minValue = 1;
    public int maxValue = 10;

    public float timeBeforePickup = 1f;

    /// <summary>
    /// Returns a randomized monetary value within the defined range.
    /// </summary>
    public int GetRandomValue()
    {
        return Random.Range(minValue, maxValue);
    }
}