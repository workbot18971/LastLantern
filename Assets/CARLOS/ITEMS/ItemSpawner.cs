using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Items Pool")]
    [Tooltip("Drag all your different item prefabs here (e.g., Coin, Gold, Diamond).")]
    [SerializeField] private GameObject[] itemPrefabs;

    [Header("Spawn Locations")]
    [Tooltip("Drag empty GameObjects placed around your map here to act as spawn anchors.")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Spawn Settings")]
    [Tooltip("How many items should spawn across the map at the start of the game?")]
    [SerializeField] private int totalItemsToSpawn = 5;

    void Start()
    {
        if (itemPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogError("ItemSpawner: Missing items or spawn points in the Inspector!", this);
            return;
        }

        SpawnItemsRandomly();
    }

    void SpawnItemsRandomly()
    {
        // Create a temporary list of available spawn points so we can track used ones
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        // Cap the spawn count to the maximum number of physical spawn points available
        int actualSpawnCount = Mathf.Min(totalItemsToSpawn, availablePoints.Count);

        for (int i = 0; i < actualSpawnCount; i++)
        {
            // 1. Pick a random spawn point from the remaining available points
            int randomPointIndex = Random.Range(0, availablePoints.Count);
            Transform chosenPoint = availablePoints[randomPointIndex];

            // Remove it from the list so no other item can spawn here this round
            availablePoints.RemoveAt(randomPointIndex);

            // 2. Pick a completely random item prefab from your item pool
            int randomItemIndex = Random.Range(0, itemPrefabs.Length);
            GameObject chosenItemPrefab = itemPrefabs[randomItemIndex];

            // 3. Spawn the item at the chosen point's position
            Instantiate(chosenItemPrefab, chosenPoint.position, Quaternion.identity);
        }

        Debug.Log($"ItemSpawner: Successfully spawned {actualSpawnCount} items across the map.");
    }
}