using System.Collections;
using UnityEngine;

// Removed the UnityEditor import to prevent build errors later

public class PitfallTrigger : MonoBehaviour
{
    [Header("Player Pitfall Settings")]
    [Tooltip("Time the player spins and falls before the Respawn/Spectate prompt appears.")]
    [SerializeField] private float fallDuration = 1.2f;

    [Tooltip("How fast the player spins while falling.")]
    [SerializeField] private float spinSpeed = -250f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null || rb.bodyType == RigidbodyType2D.Static) return;

        // Search the parent hierarchy to ensure we find the script even if colliders are on child objects
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        bool isPlayer = playerHealth != null;

        ApplyFallState(other.gameObject, rb, isPlayer);

        if (isPlayer)
        {
            StartCoroutine(PlayerPitfallSequenceCo(playerHealth, rb));
        }
    }

    private void ApplyFallState(GameObject target, Rigidbody2D rb, bool isPlayer)
    {
        Collider2D[] colliders = target.GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.isTrigger = true;
        }

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (isPlayer)
        {
            rb.constraints = RigidbodyConstraints2D.FreezePositionX;
            rb.angularVelocity = spinSpeed;
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private IEnumerator PlayerPitfallSequenceCo(PlayerHealth playerHealth, Rigidbody2D rb)
    {
        PlayerInputBroker inputBroker = playerHealth.GetComponent<PlayerInputBroker>();
        if (inputBroker != null)
        {
            inputBroker.enabled = false;
        }

        Debug.Log($"[Pitfall] Player {playerHealth.gameObject.name} is spinning and falling.");

        yield return new WaitForSeconds(fallDuration);

        // This triggers the OnDeath event, freezing the player and opening the Respawn Screen
        playerHealth.Die(DeathType.Pitfall);
    }
}