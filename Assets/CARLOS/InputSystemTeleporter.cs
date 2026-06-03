using UnityEngine;
// We must add this line to use the New Input System!
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class InputSystemTeleporter : MonoBehaviour
{
    [Header("Teleport Destination")]
    [Tooltip("Drag the Transform of where you want the player to end up here.")]
    [SerializeField] private Transform destination;

    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";

    [Header("Input Settings")]
    [Tooltip("Click the little circle icon to the right to assign your 'Interact' action here.")]
    [SerializeField] private InputActionReference interactAction;

    // Cooldown prevents infinite looping on two-way doors
    private static float lastTeleportTime = 0f;
    [SerializeField] private float cooldownTime = 0.2f;

    // Tracking variables
    private bool isPlayerInRange = false;
    private Transform playerTransform;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    // OnEnable is called when the script is turned on. We use this to "subscribe" to the input event.
    private void OnEnable()
    {
        if (interactAction != null)
        {
            interactAction.action.Enable();
            // This tells Unity: "When the interact action is performed, run the 'TryTeleport' method below."
            interactAction.action.performed += TryTeleport;
        }
    }

    // OnDisable is CRITICAL. Always unsubscribe from events to prevent memory leaks and ghost inputs!
    private void OnDisable()
    {
        if (interactAction != null)
        {
            interactAction.action.performed -= TryTeleport;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = true;
            playerTransform = other.transform;
            Debug.Log($"[InputSystemTeleporter] Player in range. Press your Interact button!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            isPlayerInRange = false;
            playerTransform = null;
        }
    }

    // This method only fires the exact moment the player presses the button
    private void TryTeleport(InputAction.CallbackContext context)
    {
        // Only proceed if the player is standing in the zone
        if (!isPlayerInRange || playerTransform == null) return;

        // Failsafe: Prevent teleporting if the cooldown is still active
        if (Time.time < lastTeleportTime + cooldownTime) return;

        if (destination != null)
        {
            lastTeleportTime = Time.time;
            playerTransform.position = destination.position;

            // CRITICAL: Force physics update for the CameraTriggerZone
            Physics2D.SyncTransforms();

            Debug.Log($"[InputSystemTeleporter] Player interacted and teleported to {destination.name}");
        }
        else
        {
            Debug.LogWarning($"[InputSystemTeleporter] No destination set on {gameObject.name}!");
        }
    }
}