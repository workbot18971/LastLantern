using UnityEngine;

public class CollectionZone : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        ItemData item = other.GetComponent<ItemData>();
        if (item != null)
        {
            if (other.transform.parent == null)
            {
                Collect(item);
            }
        }
    }

    private void Collect(ItemData item)
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(item.pointValue);
        }
        else
        {
            Debug.LogWarning("[CollectionZone] ScoreManager instance not found in the scene.");
        }

        Debug.Log($"[CollectionZone] Successfully deposited: {item.gameObject.name} (+{item.pointValue} pts)");
        Destroy(item.gameObject);
    }
}