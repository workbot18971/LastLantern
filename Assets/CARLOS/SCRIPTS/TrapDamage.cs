using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    [SerializeField] private int damageAmount = 100; // Default to 100 for instant kill

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object we hit has the PlayerHealth script
        PlayerHealth player = other.GetComponent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(damageAmount);
        }
    }
}