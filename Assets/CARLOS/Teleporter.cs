using UnityEngine;
using UnityEngine.InputSystem;

public class Teleporter : MonoBehaviour
{
    [Header("Destinations")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Input Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string interactActionName = "Interact";
    [SerializeField] private Key backupKey = Key.F;

    // -----------------------------------------------------------------------

    private bool playerIsInside = false;
    private InputAction interactAction;

    // -----------------------------------------------------------------------

    private void Update()
    {
        // F always works — no gate, no conditions
        bool fPressed = Keyboard.current != null && Keyboard.current[backupKey].wasPressedThisFrame;

        // Interact only fires when inside the trigger
        bool interactPressed = playerIsInside
                            && interactAction != null
                            && interactAction.WasPressedThisFrame();

        if (fPressed || interactPressed)
            DoTeleport();
    }

    // -----------------------------------------------------------------------

    private void DoTeleport()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("[Teleporter] Point A or Point B not assigned.");
            return;
        }

        GameObject player = GameObject.FindWithTag(playerTag);
        if (player == null)
        {
            Debug.LogError($"[Teleporter] No GameObject tagged '{playerTag}'.");
            return;
        }

        Vector2 playerPos = player.transform.position;

        // Send the player to whichever point they are FARTHER from
        // so it always feels like a genuine flip-flop no matter where they start.
        float distA = Vector2.Distance(playerPos, pointA.position);
        float distB = Vector2.Distance(playerPos, pointB.position);
        Transform destination = distA <= distB ? pointB : pointA;

        Rigidbody2D[] bodies = player.GetComponentsInChildren<Rigidbody2D>();
        if (bodies.Length > 0)
        {
            Vector2 delta = (Vector2)destination.position - bodies[0].position;
            foreach (Rigidbody2D body in bodies)
            {
                body.position += delta;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }
        }
        else
        {
            player.transform.position = destination.position;
        }

        Physics2D.SyncTransforms();
        Debug.Log($"[Teleporter] Teleported to '{destination.name}'.");
    }

    // -----------------------------------------------------------------------

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(playerTag)) return;

        playerIsInside = true;

        PlayerInput playerInput = collision.GetComponent<PlayerInput>()
                               ?? collision.GetComponentInParent<PlayerInput>();

        if (playerInput != null)
        {
            interactAction = playerInput.actions.FindAction(interactActionName);
            if (interactAction == null)
                Debug.LogWarning($"[Teleporter] Action '{interactActionName}' not found on player — use F key.");
        }
        else
        {
            Debug.LogWarning("[Teleporter] No PlayerInput on player — use F key.");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag(playerTag)) return;
        playerIsInside = false;
        interactAction = null;
    }
}