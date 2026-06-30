using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine; // Cinemachine 3.x

[RequireComponent(typeof(Rigidbody2D))]
public class SwappingProjectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 10f;

    [Header("Damage & Swap Settings")]
    [SerializeField] private int damageAmount = 50;
    [SerializeField] private GameObject replacementPrefab;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.25f);
    [SerializeField] private string cameraTargetChildName = "CameraTarget";

    private Rigidbody2D rb;
    private bool hasTriggered = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Fly forward along the local X axis
        rb.linearVelocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;

        if (collision.CompareTag("Player"))
        {
            hasTriggered = true;

            // Stop the projectile immediately
            rb.linearVelocity = Vector2.zero;
            GetComponent<Collider2D>().enabled = false;

            // Execute the swap immediately in the same frame
            ExecuteSwap(collision.gameObject);

            Destroy(gameObject);
        }
        else if (collision.CompareTag("GROUND"))
        {
            Destroy(gameObject);
        }
    }

    private void ExecuteSwap(GameObject oldPlayer)
    {
        if (replacementPrefab == null) return;

        // 1. Snapshot the player's current health state
        PlayerHealth oldHealth = oldPlayer.GetComponent<PlayerHealth>();
        int originalHealth = oldHealth != null ? oldHealth.CurrentHealth : 100;

        // 2. Disable old PlayerInput to cleanly release control devices
        PlayerInput oldInput = oldPlayer.GetComponentInChildren<PlayerInput>();
        if (oldInput != null)
        {
            oldInput.enabled = false;
        }

        // Save position/rotation before modifying the hierarchy
        Vector3 spawnPos = oldPlayer.transform.position + (Vector3)spawnOffset;
        Quaternion spawnRot = oldPlayer.transform.rotation;
        Transform oldTransform = oldPlayer.transform;

        // 3. Spawn the replacement prefab immediately
        GameObject spawned = Instantiate(replacementPrefab, spawnPos, spawnRot);

        // 4. Resolve the camera follow target
        Transform newTarget = spawned.transform;
        Transform child = spawned.transform.Find(cameraTargetChildName);
        if (child != null)
        {
            newTarget = child;
        }

        // 5. Retarget Cinemachine while the old reference is still valid
        RetargetCinemachine(oldTransform, newTarget);

        // 6. Apply the health state calculations
        PlayerHealth newHealth = spawned.GetComponent<PlayerHealth>();
        if (newHealth != null)
        {
            int targetHealth = originalHealth - damageAmount;
            int damageToApply = newHealth.MaxHealth - targetHealth;

            if (damageToApply > 0)
            {
                newHealth.TakeDamage(damageToApply);
            }
        }

        // 7. Destroy the old player now that all references have been updated
        Destroy(oldPlayer);
    }

    private void RetargetCinemachine(Transform oldTarget, Transform newTarget)
    {
        CinemachineCamera[] cams = FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include);
        foreach (CinemachineCamera cam in cams)
        {
            if (cam.Follow == null || cam.Follow == oldTarget)
                cam.Follow = newTarget;

            if (cam.LookAt == null || cam.LookAt == oldTarget)
                cam.LookAt = newTarget;
        }
    }
}