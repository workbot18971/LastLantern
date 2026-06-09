using UnityEngine;

public class DamageOnCollide : MonoBehaviour
{
    [Header("Damage Settings")]
    [Tooltip("How much health to take away from the player upon impact.")]
    [SerializeField] private int damageAmount = 25;

    [Tooltip("If checked, the object will destroy itself after hitting a player (good for projectiles/falling objects).")]
    [SerializeField] private bool destroyOnImpact = false;

    [Header("Layer Filter (Optional)")]
    [Tooltip("Set this to 'Player' layer if you only want it to touch players, or leave as Mixed/Everything.")]
    [SerializeField] private LayerMask targetLayers = ~0;

    // --- FOR RIGIDBODY2D COLLIDERS (Solid Collisions) ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check layer masks first
        if (((1 << collision.gameObject.layer) & targetLayers) != 0)
        {
            EvaluateDamage(collision.gameObject);
        }
    }

    // --- FOR TRIGGER COLLIDERS (Ghost/Overlap Hitboxes) ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & targetLayers) != 0)
        {
            EvaluateDamage(collision.gameObject);
        }
    }

    private void EvaluateDamage(GameObject target)
    {
        bool hitPlayer = false;

        // 1. Try dealing damage to your Single Player Health script
        PlayerHealth localHealth = target.GetComponent<PlayerHealth>();
        if (localHealth != null)
        {
            localHealth.TakeDamage(damageAmount);
            hitPlayer = true;
        }

        // 2. Try dealing damage to your Multiplayer Network Health script
        NetworkPlayerHealth networkHealth = target.GetComponent<NetworkPlayerHealth>();
        if (networkHealth != null)
        {
            networkHealth.TakeDamage(damageAmount);
            hitPlayer = true;
        }

        // Handle impact cleanup
        if (hitPlayer && destroyOnImpact)
        {
            Destroy(gameObject);
        }
    }
}