using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Ladder : MonoBehaviour, IInteractable
{
    [Header("Ladder Settings")]
    [SerializeField] private float climbSpeed = 5f;

    [Header("Release Zone Slots")]
    [SerializeField] private Collider2D topReleaseZone;
    [SerializeField] private Collider2D bottomReleaseZone;

    [Header("Player Script Override")]
    [Tooltip("The name of your player's movement script. Set to 'PlayerMovement' to match your script.")]
    [SerializeField] private string playerScriptName = "PlayerMovement"; // <-- UPDATED: Now matches your script name by default

    private bool isPlayerInZone = false;
    private bool isClimbing = false;
    private Rigidbody2D playerRb;
    private Collider2D playerCollider;
    private float defaultGravity;
    private MonoBehaviour playerMovementScript;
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

        if (playerCollider != null)
        {
            playerCollider.isTrigger = true;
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
        if (playerCollider == null) return false;

        Vector2 playerPoint = playerCollider.bounds.center;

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

        if (playerCollider != null)
        {
            playerCollider.isTrigger = false;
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
            playerCollider = collision.GetComponent<Collider2D>();
            playerAnimator = collision.GetComponentInChildren<Animator>(); // Cache animator to manage transitions

            currentPlayerBroker = collision.GetComponent<PlayerInputBroker>();
            playerMovementScript = collision.GetComponent(playerScriptName) as MonoBehaviour;

            if (playerMovementScript == null)
            {
                Debug.LogWarning($"[Ladder] Could not find movement script named '{playerScriptName}' on the player. Please verify spelling in the inspector.");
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
            playerCollider = null;
            playerAnimator = null;
            currentPlayerBroker = null;
            playerMovementScript = null;
        }
    }
}