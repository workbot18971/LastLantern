using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Ladder : MonoBehaviour, IInteractable
{
    [Header("Ladder Settings")]
    [SerializeField] private float climbSpeed = 5f;

    [Header("Release Zone Slots")]
    [SerializeField] private Collider2D topReleaseZone;
    [SerializeField] private Collider2D bottomReleaseZone;

    private bool isPlayerInZone = false;
    private bool isClimbing = false;
    private Rigidbody2D playerRb;

    // Store all colliders (including child colliders) and their original trigger states
    private List<Collider2D> playerColliders = new List<Collider2D>();
    private List<bool> originalTriggerStates = new List<bool>();

    private float defaultGravity;

    // Direct, strongly typed reference to PlayerMovement
    private PlayerMovement playerMovementScript;
    private Animator playerAnimator; // Cached to reset parameters when climbing

    private PlayerInputBroker currentPlayerBroker;

    private void Start()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void FixedUpdate()
    {
        // Move strictly up and down when climbing. Horizontal velocity is locked.
        if (isClimbing && playerRb != null && currentPlayerBroker != null)
        {
            Vector2 moveInput = currentPlayerBroker.MoveInput;
            playerRb.linearVelocity = new Vector2(0f, moveInput.y * climbSpeed);
        }
    }

    // ==========================================
    // INTERFACE IMPLEMENTATION (IInteractable)
    // ==========================================

    public void Interact()
    {
        if (isPlayerInZone)
        {
            ToggleClimbing();
        }
    }

    // ==========================================
    // CLIMBING LOGIC
    // ==========================================

    private void ToggleClimbing()
    {
        if (!isClimbing)
        {
            StartClimbing();
        }
        else
        {
            AttemptToLetGo();
        }
    }

    private void StartClimbing()
    {
        isClimbing = true;
        defaultGravity = playerRb.gravityScale;
        playerRb.gravityScale = 0f;
        playerRb.linearVelocity = Vector2.zero;

        // Reset the running animation speed so the character doesn't look like they are running in place
        if (playerAnimator != null)
        {
            playerAnimator.SetFloat("Speed", 0f);
        }

        // Snap instantly to the horizontal center of the ladder
        playerRb.transform.position = new Vector3(
            transform.position.x,
            playerRb.transform.position.y,
            playerRb.transform.position.z
        );

        // Disable physical collisions for all collected player colliders
        for (int i = 0; i < playerColliders.Count; i++)
        {
            if (playerColliders[i] != null)
            {
                playerColliders[i].isTrigger = true;
            }
        }

        // Disable standard horizontal player movement
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = false;
        }
    }

    private void AttemptToLetGo()
    {
        if (IsPlayerInSafeZone())
        {
            isClimbing = false;
            ResetPlayerPhysics();
        }
        else
        {
            Debug.LogWarning("[Ladder] You cannot let go here. You are not in a designated exit zone.");
        }
    }

    private bool IsPlayerInSafeZone()
    {
        if (playerColliders == null || playerColliders.Count == 0 || playerColliders[0] == null)
            return false;

        // Uses the primary collider's bounds for the safety check
        Vector2 playerPoint = playerColliders[0].bounds.center;

        bool inTop = topReleaseZone != null && topReleaseZone.OverlapPoint(playerPoint);
        bool inBottom = bottomReleaseZone != null && bottomReleaseZone.OverlapPoint(playerPoint);

        return inTop || inBottom;
    }

    private void ResetPlayerPhysics()
    {
        if (playerRb != null)
        {
            playerRb.gravityScale = defaultGravity;
        }

        // Restore original trigger states for all player colliders
        for (int i = 0; i < playerColliders.Count; i++)
        {
            if (playerColliders[i] != null && i < originalTriggerStates.Count)
            {
                playerColliders[i].isTrigger = originalTriggerStates[i];
            }
        }

        // Re-enable horizontal player movement
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
        }
    }

    // ==========================================
    // TRIGGER DETECTION
    // ==========================================

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = true;
            playerRb = collision.GetComponent<Rigidbody2D>();
            playerAnimator = collision.GetComponentInChildren<Animator>();
            currentPlayerBroker = collision.GetComponent<PlayerInputBroker>();
            playerMovementScript = collision.GetComponent<PlayerMovement>();

            // Find all colliders on the player object AND its children
            playerColliders.Clear();
            originalTriggerStates.Clear();
            collision.GetComponentsInChildren<Collider2D>(includeInactive: true, playerColliders);

            foreach (var col in playerColliders)
            {
                originalTriggerStates.Add(col.isTrigger);
            }

            if (playerMovementScript == null)
            {
                Debug.LogWarning($"[Ladder] Could not find 'PlayerMovement' component on {collision.gameObject.name}. Horizontal movement will not disable while climbing.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = false;

            if (isClimbing)
            {
                isClimbing = false;
                ResetPlayerPhysics();
            }

            playerRb = null;
            playerColliders.Clear();
            originalTriggerStates.Clear();
            playerAnimator = null;
            currentPlayerBroker = null;
            playerMovementScript = null;
        }
    }
}