using UnityEngine;

public class ItemData : MonoBehaviour
{
    [Header("Rarity Settings")]
    [Tooltip("Higher weight = more common. Lower weight = rarer. (e.g., Common = 80, Rare = 20)")]
    public int spawnWeight = 50;

    [Header("Score Settings")]
    [Tooltip("How many points this specific item is worth.")]
    public int pointValue = 100;
}