using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class SwappingProjectile : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 10f;

    [Header("Swap Settings")]
    [SerializeField] private GameObject replacementPrefab;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.25f);

    private Rigidbody2D rb;
    private bool hasTriggered = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Move forward along the local X axis
        rb.linearVelocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;

        if (collision.CompareTag("Player"))
        {
            hasTriggered = true;

            // Neutralize projectile physics and collision immediately on impact
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;

            if (TryGetComponent<Collider2D>(out var col))
            {
                col.enabled = false;
            }

            // Run the simple swap
            ExecuteSimpleSwap(collision.gameObject);

            Destroy(gameObject);
        }
        else if (collision.CompareTag("GROUND"))
        {
            Destroy(gameObject);
        }
    }

    private void ExecuteSimpleSwap(GameObject oldPlayer)
    {
        if (replacementPrefab == null) return;

        // 1. Disable the old PlayerInput to release the controller/keyboard
        PlayerInput oldInput = oldPlayer.GetComponentInChildren<PlayerInput>();
        if (oldInput != null)
        {
            oldInput.enabled = false;
        }

        // 2. Spawn the new player prefab
        Vector3 spawnPos = oldPlayer.transform.position + (Vector3)spawnOffset;
        GameObject spawned = Instantiate(replacementPrefab, spawnPos, oldPlayer.transform.rotation);

        // 3. Update the Camera Target Manager reference
        if (CameraTargetManager.Instance != null)
        {
            CameraTargetManager.Instance.UpdatePlayerReference(spawned.transform);
        }

        // 4. Destroy the old player object
        Destroy(oldPlayer);
    }
}