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
        foreach (Transform child in transform)
        {
            allPillars.Add(child);
            child.gameObject.SetActive(false);
        }

        if (allPillars.Count == 0) return;

        int actualMax = Mathf.Min(maxPillars, allPillars.Count);
        int numToActivate = Random.Range(minPillars, actualMax + 1);

        ShuffleList(allPillars);

        for (int i = 0; i < numToActivate; i++)
        {
            Transform selectedPillar = allPillars[i];
            selectedPillar.gameObject.SetActive(true);

            RandomizePillarItem(selectedPillar);
        }
    }

    private void RandomizePillarItem(Transform pillar)
    {
        int childItemCount = pillar.childCount;
        if (childItemCount == 0) return;

        int totalWeight = 0;
        List<ItemData> itemComponents = new List<ItemData>();

        // 1. Gather weights from all child items
        for (int i = 0; i < childItemCount; i++)
        {
            Transform child = pillar.GetChild(i);
            ItemData data = child.GetComponent<ItemData>();

            // Safety net: If you forgot to add ItemData to an object, give it a default baseline
            if (data == null)
            {
                data = child.gameObject.AddComponent<ItemData>();
                data.spawnWeight = 50;
                data.pointValue = 0;
            }

            itemComponents.Add(data);
            totalWeight += data.spawnWeight;
        }

        // 2. Pick a random number based on total weight
        int rolledNumber = Random.Range(0, totalWeight);
        int weightCounter = 0;
        int selectedIndex = 0;

        // 3. Determine which item won the roll
        for (int i = 0; i < itemComponents.Count; i++)
        {
            weightCounter += itemComponents[i].spawnWeight;
            if (rolledNumber < weightCounter)
            {
                selectedIndex = i;
                break;
            }
        }

        // 4. Activate the winning item, turn off the rest
        for (int i = 0; i < childItemCount; i++)
        {
            pillar.GetChild(i).gameObject.SetActive(i == selectedIndex);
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