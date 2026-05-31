using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Header("Item Config")]
    [Tooltip("How many points this specific item gives when picked up.")]
    [SerializeField] private int scoreValue = 10;

    [Header("Collision Settings")]
    [SerializeField] private string playerTag = "Player";

    [Header("Optional Polish")]
    [Tooltip("Optional: Spawn a particle effect when picked up.")]
    [SerializeField] private GameObject pickupEffectPrefab;
    [Tooltip("Optional: Play a sound effect from this position when picked up.")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField][Range(0f, 1f)] private float soundVolume = 0.7f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the thing touching the item is the player
        if (collision.CompareTag(playerTag))
        {
            Collect();
        }
    }

    private void Collect()
    {
        // Add this item's specific score to the manager
        if (GameScoreManager.Instance != null)
        {
            GameScoreManager.Instance.AddScore(scoreValue);
        }

        // Trigger optional sound effects
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);
        }

        // Trigger optional particle effects
        if (pickupEffectPrefab != null)
        {
            Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);
        }

        // Remove the item from the map
        Destroy(gameObject);
    }
}