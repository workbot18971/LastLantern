using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class Ladder : MonoBehaviour
{
    [Header("Ladder Settings")]
    public float climbSpeed = 5f;

    [Header("Release Zone Slots")]
    public Collider2D topReleaseZone;
    public Collider2D bottomReleaseZone;

    [Header("Player Script Override")]
    [Tooltip("Type the EXACT name of your Player's movement script component (e.g., 'PlayerController' or 'PlayerMovement')")]
    public string playerScriptName = "PlayerController";

    [Header("Input Action Names")]
    public string interactActionName = "Interact";
    public string moveActionName = "Move";

    private bool isPlayerInZone = false;
    private bool isClimbing = false;
    private Rigidbody2D playerRb;
    private Collider2D playerCollider;
    private float defaultGravity;
    private MonoBehaviour playerMovementScript; // Tracks the player's script dynamically

    private PlayerInput playerInput;
    private InputAction interactAction;
    private InputAction moveAction;

    void Start()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void Update()
    {
        if (isPlayerInZone && interactAction != null && interactAction.WasPressedThisFrame())
        {
            ToggleClimbing();
        }
    }

    void FixedUpdate()
    {
        if (isClimbing && playerRb != null && moveAction != null)
        {
            Vector2 moveInput = moveAction.ReadValue<Vector2>();

            // Move strictly up and down. Horizontal is completely locked to 0.
            playerRb.linearVelocity = new Vector2(0f, moveInput.y * climbSpeed);
        }
    }

    private void ToggleClimbing()
    {
        if (!isClimbing)
        {
            // --- START CLIMBING ---
            isClimbing = true;
            defaultGravity = playerRb.gravityScale;
            playerRb.gravityScale = 0f;
            playerRb.linearVelocity = Vector2.zero;

            // Snap instantly to center
            playerRb.transform.position = new Vector3(transform.position.x, playerRb.transform.position.y, playerRb.transform.position.z);

            if (playerCollider != null) playerCollider.isTrigger = true;

            // DISABLE THE PLAYER'S MOVEMENT SYSTEM
            if (playerMovementScript != null)
            {
                playerMovementScript.enabled = false;
            }
        }
        else
        {
            // --- ATTEMPT TO LET GO ---
            if (IsPlayerInSafeZone())
            {
                isClimbing = false;
                ResetPlayerPhysics();
            }
            else
            {
                Debug.LogWarning("You can't let go here! You are not in a designated exit zone.");
            }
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
        if (playerRb != null) playerRb.gravityScale = defaultGravity;
        if (playerCollider != null) playerCollider.isTrigger = false;

        // RE-ENABLE THE PLAYER'S MOVEMENT SYSTEM
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = true;
            playerRb = collision.GetComponent<Rigidbody2D>();
            playerCollider = collision.GetComponent<Collider2D>();
            playerInput = collision.GetComponent<PlayerInput>();

            // Dynamically look for your specific player script using the string name provided
            playerMovementScript = collision.GetComponent(playerScriptName) as MonoBehaviour;

            if (playerMovementScript == null)
            {
                Debug.LogWarning($"Ladder couldn't find a script named '{playerScriptName}' on the player. Check your spelling in the Inspector!");
            }

            if (playerInput != null)
            {
                interactAction = playerInput.actions.FindAction(interactActionName);
                moveAction = playerInput.actions.FindAction(moveActionName);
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

            interactAction = null;
            moveAction = null;
            playerRb = null;
            playerCollider = null;
            playerInput = null;
            playerMovementScript = null;
        }
    }
}