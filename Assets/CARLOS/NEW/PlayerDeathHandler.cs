using UnityEngine;
using Unity.Cinemachine; // Modern Cinemachine v3 Namespace

public class PlayerDeathHandler : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private CinemachineCamera virtualCamera; // Modern Cinemachine v3 Class name

    [Header("Prefabs to Spawn")]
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
    [Tooltip("Drag the scripts (e.g., movement, input broker) you want disabled when dead.")]
    [SerializeField] private MonoBehaviour[] scriptsToDisable;
    [Tooltip("Drag the player's physics/interaction colliders here.")]
    [SerializeField] private Collider2D[] collidersToDisable;
    [Tooltip("Drag the player's visual sprite renderers here.")]
    [SerializeField] private SpriteRenderer[] spritesToHide;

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
        // 1. Disable player control and collision
        DisablePlayerPhysicsAndInput();

        // 2. Spawn the head and body pieces
        GameObject spawnedHead = InstantiateGib(headPrefab, headSpawnPoint.position);
        GameObject spawnedBody = InstantiateGib(bodyPrefab, bodySpawnPoint.position);

        // 3. Attach blood particles to the flying pieces
        AttachBlood(spawnedHead);
        AttachBlood(spawnedBody);

        // 4. Apply customizable 2D explosion forces
        Vector2 explosionOrigin = transform.position;
        ApplyExplosionToGib(spawnedHead, explosionOrigin);
        ApplyExplosionToGib(spawnedBody, explosionOrigin);

        // 5. Direct Cinemachine to follow the head
        UpdateCameraTarget(spawnedHead.transform);
    }

    private void DisablePlayerPhysicsAndInput()
    {
        // Disable movement/input scripts
        foreach (var script in scriptsToDisable)
        {
            if (script != null) script.enabled = false;
        }

        // Disable standard colliders
        foreach (var col in collidersToDisable)
        {
            if (col != null) col.enabled = false;
        }

        // Hide main character sprites
        foreach (var sprite in spritesToHide)
        {
            if (sprite != null) sprite.enabled = false;
        }

        // Safely freeze and disable physics simulation without changing the body type to Static
        if (TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
            rb.simulated = false; // Turns off all physics interactions on this Rigidbody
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