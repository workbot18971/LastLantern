using System.Collections;
using UnityEngine;

public class PitfallTrigger : MonoBehaviour
{
    [Header("Player Pitfall Settings")]
    [Tooltip("Time the player spins and falls before the Respawn/Spectate prompt appears.")]
    [SerializeField] private float fallDuration = 1.2f;

    [Tooltip("The starting spin speed when the player first falls.")]
    [SerializeField] private float initialSpinSpeed = -50f;

    [Tooltip("The maximum spin speed reached at the end of the fall.")]
    [SerializeField] private float maxSpinSpeed = -1000f;

    [Tooltip("Higher numbers make the spin accelerate more aggressively near the end of the fall.")]
    [SerializeField] private float spinCurveExponent = 3f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null || rb.bodyType == RigidbodyType2D.Static) return;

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
            rb.angularVelocity = initialSpinSpeed;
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

        // Disable slope alignment so it stops overriding the physics-based rotation
        PlayerSlopeAlignment slopeAlignment = playerHealth.GetComponentInChildren<PlayerSlopeAlignment>();
        if (slopeAlignment != null)
        {
            slopeAlignment.enabled = false;
        }

        // Disable tracking delay instantly so the camera stays locked on the fast-falling player
        if (CameraTargetManager.Instance != null)
        {
            CameraTargetManager.Instance.DisableDamping();
        }

        Debug.Log($"[Pitfall] Player {playerHealth.gameObject.name} is spinning and accelerating.");

        float elapsed = 0f;

        while (elapsed < fallDuration)
        {
            if (rb == null) yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fallDuration);

            float currentSpinSpeed = Mathf.Lerp(initialSpinSpeed, maxSpinSpeed, Mathf.Pow(t, spinCurveExponent));
            rb.angularVelocity = currentSpinSpeed;

            yield return null;
        }

        playerHealth.Die(DeathType.Pitfall);
    }
}