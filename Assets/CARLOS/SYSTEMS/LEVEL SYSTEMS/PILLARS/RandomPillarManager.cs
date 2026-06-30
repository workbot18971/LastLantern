using UnityEngine;
using System.Collections.Generic;

public class RandomPillarManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    public int minPillars = 1;
    public int maxPillars = 5;

    void Start()
    {
        RandomizePillars();
    }

    public void RandomizePillars()
    {
        List<Transform> allPillars = new List<Transform>();

        // Gather all pillars (children of this manager)
        foreach (Transform child in transform)
        {
            allPillars.Add(child);
            child.gameObject.SetActive(false); // Turn them all off initially
        }

        if (allPillars.Count == 0) return;

        // Ensure min and max values are capped by the actual number of pillars available
        int actualMin = Mathf.Min(minPillars, allPillars.Count);
        int actualMax = Mathf.Min(maxPillars, allPillars.Count);

        // Safety check to ensure min does not exceed max
        if (actualMin > actualMax)
        {
            actualMin = actualMax;
        }

        int numToActivate = Random.Range(actualMin, actualMax + 1);

        ShuffleList(allPillars);

        // Turn on the winners
        for (int i = 0; i < numToActivate; i++)
        {
            Transform selectedPillar = allPillars[i];
            selectedPillar.gameObject.SetActive(true);
            RandomizePillarItem(selectedPillar);
        }
    }

    private void RandomizePillarItem(Transform pillar)
    {
        // Only get children that are actually meant to be items
        ItemData[] potentialItems = pillar.GetComponentsInChildren<ItemData>(true);

        if (potentialItems.Length == 0) return;

        int totalWeight = 0;

        // 1. Gather total weight
        foreach (ItemData item in potentialItems)
        {
            totalWeight += item.spawnWeight;
            item.gameObject.SetActive(false); // Turn all items off to start
        }

        // 2. Roll the dice
        int rolledNumber = Random.Range(0, totalWeight);
        int weightCounter = 0;
        ItemData winningItem = null;

        // 3. Find the winner
        foreach (ItemData item in potentialItems)
        {
            weightCounter += item.spawnWeight;
            if (rolledNumber < weightCounter)
            {
                winningItem = item;
                break;
            }
        }

        // 4. Activate the winning item
        if (winningItem != null)
        {
            winningItem.gameObject.SetActive(true);
        }
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}