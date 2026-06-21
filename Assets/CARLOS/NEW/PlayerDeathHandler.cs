using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class PlayerDeathHandler : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private Animator animator;

    [Header("Death Animation")]
    [SerializeField] private string deathTriggerName = "Die";
    [SerializeField] private float timeBeforeDestroying = 1.5f; // Time for animation to finish before clearing the body

    [Header("Prefabs to Spawn Instantly")]
    [SerializeField] private GameObject headPrefab;
    [SerializeField] private GameObject bodyPrefab;

    [Header("Spawn Locations")]
    [SerializeField] private Transform headSpawnPoint;
    [SerializeField] private Transform bodySpawnPoint;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionForce = 10f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float torqueAmount = 180f;

    [Header("Blood Particles")]
    [SerializeField] private GameObject bloodParticlePrefab;

    [Header("Components to Disable on Death")]
    [SerializeField] private MonoBehaviour[] scriptsToDisable;
    [SerializeField] private Collider2D[] collidersToDisable;
    [SerializeField] private SpriteRenderer[] spritesToHide;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath -= HandleDeath;
        }
    }

    private void HandleDeath()
    {
        // 1. Disable inputs and physics instantly
        DisableInputAndPhysics();

        // 2. Play the death animation on the main character instantly
        if (animator != null)
        {
            animator.SetTrigger(deathTriggerName);
        }

        // 3. Spawn flying pieces and blood instantly at the same time
        GameObject spawnedHead = InstantiateGib(headPrefab, headSpawnPoint.position);
        GameObject spawnedBody = InstantiateGib(bodyPrefab, bodySpawnPoint.position);

        AttachBlood(spawnedHead);
        AttachBlood(spawnedBody);

        Vector2 explosionOrigin = transform.position;
        ApplyExplosionToGib(spawnedHead, explosionOrigin);
        ApplyExplosionToGib(spawnedBody, explosionOrigin);

        // 4. Set the camera to follow the flying piece instantly
        UpdateCameraTarget(spawnedHead.transform);

        // 5. Clean up the main player object after the animation completes
        StartCoroutine(CleanUpMainPlayerCo());
    }

    private void DisableInputAndPhysics()
    {
        // Disable scripts (movement, input brokers)
        foreach (var script in scriptsToDisable)
        {
            if (script != null) script.enabled = false;
        }

        // Disable standard colliders so they don't block other things
        foreach (var col in collidersToDisable)
        {
            if (col != null) col.enabled = false;
        }

        // Stop physics simulation on the main character
        if (TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
            rb.simulated = false;
        }
    }

    private IEnumerator CleanUpMainPlayerCo()
    {
        yield return new WaitForSeconds(timeBeforeDestroying);

        // Hide main character sprites after the animation finishes
        foreach (var sprite in spritesToHide)
        {
            if (sprite != null) sprite.enabled = false;
        }

        if (animator != null)
        {
            animator.enabled = false;
        }
    }

    private GameObject InstantiateGib(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return null;
        return Instantiate(prefab, position, Quaternion.identity);
    }

    private void AttachBlood(GameObject targetPiece)
    {
        if (targetPiece == null || bloodParticlePrefab == null) return;

        GameObject blood = Instantiate(bloodParticlePrefab, targetPiece.transform.position, Quaternion.identity, targetPiece.transform);

        if (blood.TryGetComponent<ParticleSystem>(out var ps))
        {
            ps.Play();
        }
    }

    private void ApplyExplosionToGib(GameObject gib, Vector2 explosionOrigin)
    {
        if (gib == null) return;

        if (gib.TryGetComponent<Rigidbody2D>(out var rb))
        {
            Vector2 forceDirection = rb.position - explosionOrigin;
            float distance = forceDirection.magnitude;

            if (distance < 0.05f)
            {
                forceDirection = new Vector2(Random.Range(-0.5f, 0.5f), 1f).normalized;
            }
            else
            {
                forceDirection.Normalize();
            }

            float forceStrength = Mathf.Lerp(explosionForce, 0f, distance / explosionRadius);
            rb.AddForce(forceDirection * forceStrength, ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-torqueAmount, torqueAmount), ForceMode2D.Impulse);
        }
    }

    private void UpdateCameraTarget(Transform target)
    {
        if (virtualCamera != null && target != null)
        {
            virtualCamera.Follow = target;
            virtualCamera.LookAt = target;
        }
    }
}