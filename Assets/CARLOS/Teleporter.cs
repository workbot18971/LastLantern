using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Teleporter : MonoBehaviour
{
    [Header("Teleport Destination")]
    [Tooltip("Drag the Transform of where you want the player to end up here.")]
    [SerializeField] private Transform destination;

    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";

    // A static variable is shared by EVERY teleporter in your game.
    // This tracks the exact time the player last used ANY door.
    private static float lastTeleportTime = 0f;

    [Tooltip("How many seconds before the player can teleport again?")]
    [SerializeField] private float cooldownTime = 0.2f;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            // Failsafe: Check if the cooldown has finished before teleporting
            if (Time.time < lastTeleportTime + cooldownTime)
            {
                return; // Ignore the trigger, we just teleported!
            }

            if (destination != null)
            {
                // Record the time of this teleport so the destination door doesn't instantly trigger
                lastTeleportTime = Time.time;

                other.transform.position = destination.position;
                Physics2D.SyncTransforms();

                Debug.Log($"[Teleporter] Teleported {other.name} to {destination.gameObject.name}");
            }
            else
            {
                Debug.LogWarning($"[Teleporter] No destination set on {gameObject.name}!");
            }
        }
    }
}