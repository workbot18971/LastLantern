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
        if (!enabled) return;

        // Check layer masks first
        if (((1 << collision.gameObject.layer) & targetLayers) != 0)
        {
            EvaluateDamage(collision.gameObject, collision.collider);
        }
    }

    // --- FOR TRIGGER COLLIDERS (Ghost/Overlap Hitboxes) ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!enabled) return;

        // Check layer masks first
        if (((1 << collision.gameObject.layer) & targetLayers) != 0)
        {
            EvaluateDamage(collision.gameObject, collision);
        }
    }

    private void EvaluateDamage(GameObject target, Collider2D hitCollider)
    {
        // Check if the specific collider we touched has our body part script
        PlayerBodyPart bodyPart = hitCollider.GetComponent<PlayerBodyPart>();

        // If it doesn't have the script, or is set to not be vulnerable, ignore it.
        // This naturally filters out feet, sensors, and interaction triggers.
        if (bodyPart == null || !bodyPart.IsVulnerable)
        {
            return;
        }

        bool hitPlayer = false;

        // Use GetComponentInParent in case the collider that was hit is a child 
        // of the main Player object where the health scripts reside.
        PlayerHealth localHealth = target.GetComponentInParent<PlayerHealth>();
        if (localHealth != null)
        {
            localHealth.TakeDamage(damageAmount);
            hitPlayer = true;
        }

        NetworkPlayerHealth networkHealth = target.GetComponentInParent<NetworkPlayerHealth>();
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