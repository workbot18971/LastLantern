using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Teleporter : MonoBehaviour, IInteractable
{
    [Header("Teleport Destination")]
    [Tooltip("Drag the Transform of where you want the player to end up here.")]
    [SerializeField] private Transform destination;

    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";

    // Tracks the exact time any teleporter was last used
    private static float lastTeleportTime = 0f;

    [Tooltip("How many seconds before the player can teleport again?")]
    [SerializeField] private float cooldownTime = 0.2f;

    // Stores the player's transform while they are standing inside the trigger
    private Transform playerInside;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            // We grab 'transform.root' to ensure we move the main parent object 
            // (where the Rigidbody2D/movement script usually sits) rather than a child collider.
            playerInside = other.transform.root;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInside = null;
        }
    }

    // ==========================================
    // FULFILLING THE INTERFACE CONTRACT
    // ==========================================

    public void Interact()
    {
        // Failsafe: Check if the cooldown has finished
        if (Time.time < lastTeleportTime + cooldownTime)
        {
            return;
        }

        // Ensure we have a player to teleport and a place to send them
        if (playerInside != null && destination != null)
        {
            lastTeleportTime = Time.time;

            // Move the player to the destination
            playerInside.position = destination.position;

            // This tells Unity's physics engine to instantly update the player's position.
            // This immediately fires OnTriggerExit2D for this teleporter and OnTriggerEnter2D 
            // for the destination teleporter (if there is one).
            Physics2D.SyncTransforms();

            Debug.Log($"[Teleporter] Teleported {playerInside.name} to {destination.gameObject.name}");
        }
        else if (destination == null)
        {
            Debug.LogWarning($"[Teleporter] No destination set on {gameObject.name}!");
        }
    }
}