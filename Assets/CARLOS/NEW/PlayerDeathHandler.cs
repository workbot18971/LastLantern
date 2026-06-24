using System;
using System.Collections;
using System.Collections.Generic; // Added for Dictionary
using UnityEngine;
using Unity.Cinemachine;

public class PlayerDeathHandler : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private Animator animator;

    [Header("UI Spectator/Respawn Panels")]
    [Tooltip("The prompt asking the player if they want to Respawn or Spectate.")]
    [SerializeField] private GameObject spectatorPromptPanel;

    [Tooltip("The panel containing 'Next' and 'Previous' spectator buttons.")]
    [SerializeField] private GameObject spectatorControlsPanel;

    [Header("Death Animation")]
    [SerializeField] private string deathTriggerName = "Die";
    [SerializeField] private float timeBeforeDestroying = 1.5f;

    [Header("Prefabs to Spawn (Gib Death Only)")]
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

    public event Action OnSpectatorStarted;

    private float originalGravityScale = 1f;
    private RigidbodyConstraints2D originalConstraints;
    private Rigidbody2D rb2d;
    private Coroutine cleanupCoroutine;

    // Dictionary to safely cache the original trigger states of your player's colliders
    private Dictionary<Collider2D, bool> originalTriggerStates = new Dictionary<Collider2D, bool>();

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        rb2d = GetComponent<Rigidbody2D>();
        if (rb2d != null)
        {
            originalGravityScale = rb2d.gravityScale;
            originalConstraints = rb2d.constraints;
        }

        // Cache your colliders' original trigger states (keeps sensors/ground-checks intact)
        Collider2D[] allColliders = GetComponentsInChildren<Collider2D>(true);
        foreach (Collider2D col in allColliders)
        {
            if (col != null)
            {
                originalTriggerStates[col] = col.isTrigger;
            }
        }
    }

    private void Start()
    {
        if (spectatorPromptPanel != null) spectatorPromptPanel.SetActive(false);
        if (spectatorControlsPanel != null) spectatorControlsPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath += HandleDeath;
            playerHealth.OnRespawn += HandleRespawn;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath -= HandleDeath;
            playerHealth.OnRespawn -= HandleRespawn;
        }
    }

    private void HandleDeath(DeathType deathType)
    {
        DisableInputAndPhysics(deathType);

        if (deathType == DeathType.StandardGib)
        {
            if (animator != null)
            {
                animator.SetTrigger(deathTriggerName);
            }

            GameObject spawnedHead = InstantiateGib(headPrefab, headSpawnPoint.position);
            GameObject spawnedBody = InstantiateGib(bodyPrefab, bodySpawnPoint.position);

            AttachBlood(spawnedHead);
            AttachBlood(spawnedBody);

            Vector2 explosionOrigin = transform.position;
            ApplyExplosionToGib(spawnedHead, explosionOrigin);
            ApplyExplosionToGib(spawnedBody, explosionOrigin);

            UpdateCameraTarget(spawnedHead.transform);

            cleanupCoroutine = StartCoroutine(CleanUpMainPlayerCo());
        }

        if (spectatorPromptPanel != null)
        {
            spectatorPromptPanel.SetActive(true);
        }
    }

    private void HandleRespawn()
    {
        if (cleanupCoroutine != null)
        {
            StopCoroutine(cleanupCoroutine);
            cleanupCoroutine = null;
        }

        if (spectatorPromptPanel != null) spectatorPromptPanel.SetActive(false);
        if (spectatorControlsPanel != null) spectatorControlsPanel.SetActive(false);

        // Reset rotation back to upright (reverses the pitfall spin)
        transform.rotation = Quaternion.identity;

        // Re-enable player scripts
        foreach (var script in scriptsToDisable)
        {
            if (script != null) script.enabled = true;
        }

        // Revert colliders back to their precise original trigger settings
        Collider2D[] allColliders = GetComponentsInChildren<Collider2D>(true);
        foreach (Collider2D col in allColliders)
        {
            if (col != null)
            {
                if (originalTriggerStates.TryGetValue(col, out bool wasTrigger))
                {
                    col.isTrigger = wasTrigger;
                }
                else
                {
                    col.isTrigger = false;
                }
                col.enabled = true;
            }
        }

        foreach (var sprite in spritesToHide)
        {
            if (sprite != null) sprite.enabled = true;
        }

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("Idle");
        }

        if (rb2d != null)
        {
            rb2d.simulated = true;
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0f;
            rb2d.gravityScale = originalGravityScale;
            rb2d.constraints = originalConstraints; // Locks rotation back to normal
        }

        if (CameraTargetManager.Instance != null)
        {
            CameraTargetManager.Instance.ResetToPlayer();
        }
        else
        {
            UpdateCameraTarget(transform);
        }
    }

    public void ConfirmSpectate()
    {
        if (spectatorPromptPanel != null) spectatorPromptPanel.SetActive(false);
        EnableSpectatorMode();
    }

    private void EnableSpectatorMode()
    {
        if (spectatorControlsPanel != null) spectatorControlsPanel.SetActive(true);

        OnSpectatorStarted?.Invoke();

        if (CameraTargetManager.Instance != null)
        {
            CameraTargetManager.Instance.StartFollowingAlternate();
        }
    }

    private void DisableInputAndPhysics(DeathType deathType)
    {
        foreach (var script in scriptsToDisable)
        {
            if (script != null) script.enabled = false;
        }

        if (deathType == DeathType.Pitfall)
        {
            return;
        }

        foreach (var col in collidersToDisable)
        {
            if (col != null) col.enabled = false;
        }

        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0f;
            rb2d.gravityScale = 0f;
            rb2d.simulated = false;
        }
    }

    private IEnumerator CleanUpMainPlayerCo()
    {
        yield return new WaitForSeconds(timeBeforeDestroying);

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
                forceDirection = new Vector2(UnityEngine.Random.Range(-0.5f, 0.5f), 1f).normalized;
            }
            else
            {
                forceDirection.Normalize();
            }

            float forceStrength = Mathf.Lerp(explosionForce, 0f, distance / explosionRadius);
            rb.AddForce(forceDirection * forceStrength, ForceMode2D.Impulse);
            rb.AddTorque(UnityEngine.Random.Range(-torqueAmount, torqueAmount), ForceMode2D.Impulse);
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