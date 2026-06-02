using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DoorTrapController : MonoBehaviour
{
    [Header("Sprite Swap Settings")]
    [Tooltip("The SpriteRenderer of the trap that will change images.")]
    [SerializeField] private SpriteRenderer trapSpriteRenderer;
    [Tooltip("The image the trap changes into temporarily.")]
    [SerializeField] private Sprite activeTrapSprite;
    [Tooltip("How many seconds the active sprite stays before reverting back to the original.")]
    [SerializeField] private float imageDuration = 2.0f;

    [Header("Teleport Settings")]
    [Tooltip("An empty GameObject placed where you want the player to teleport.")]
    [SerializeField] private Transform teleportDestination;

    [Header("Layer Adjustments")]
    [Tooltip("Changes the Unity Physics Layer of the player (Requires a layer named 'Foreground' in your project settings).")]
    [SerializeField] private string physicsLayerName = "Foreground";
    [Tooltip("Changes the 2D Sprite Sorting Layer of the player.")]
    [SerializeField] private string sortingLayerName = "Foreground";

    [Header("System Settings")]
    [SerializeField] private string playerTag = "Player";

    [Header("Live Diagnostics (Debug Only)")]
    [SerializeField] private bool playerIsInside = false;
    [SerializeField] private bool isTrapRunning = false;

    private Sprite originalSprite;
    private GameObject playerGameObject;

    void Awake()
    {
        // Forces the attached Box Collider 2D to be a trigger zone automatically
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void Start()
    {
        if (trapSpriteRenderer == null)
        {
            trapSpriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (trapSpriteRenderer != null)
        {
            originalSprite = trapSpriteRenderer.sprite;
        }
    }

    // --- CALLED BY TV SYSTEM & TRAP DEBUGGER ---
    public void TriggerTrapRemotely()
    {
        if (isTrapRunning) return;

        Debug.Log($"[DoorTrapController] on '{gameObject.name}': Signal received.");
        StartCoroutine(TrapSequenceRoutine());
    }

    private IEnumerator TrapSequenceRoutine()
    {
        isTrapRunning = true;

        // 1. IMMEDIATELY switch the sprite to show the trap opened/activated regardless
        if (trapSpriteRenderer != null && activeTrapSprite != null)
        {
            trapSpriteRenderer.sprite = activeTrapSprite;
        }

        // 2. ONLY affect the player if they are physically inside the trigger area
        if (playerIsInside && playerGameObject != null)
        {
            Debug.Log($"[DoorTrapController]: Player captured! Executing teleport sequence.");

            // Teleport the player
            if (teleportDestination != null)
            {
                playerGameObject.transform.position = teleportDestination.position;
            }
            else
            {
                Debug.LogWarning("DoorTrapController: Teleport Destination is missing from the Inspector!", this);
            }

            // Disable all player collisions
            Collider2D[] playerColliders = playerGameObject.GetComponentsInChildren<Collider2D>();
            foreach (Collider2D col in playerColliders)
            {
                col.enabled = false;
            }

            // Adjust Layers to Foreground
            int layerIndex = LayerMask.NameToLayer(physicsLayerName);
            if (layerIndex != -1)
            {
                playerGameObject.layer = layerIndex;
                foreach (Transform child in playerGameObject.transform)
                {
                    child.gameObject.layer = layerIndex;
                }
            }

            SpriteRenderer playerSR = playerGameObject.GetComponent<SpriteRenderer>() ?? playerGameObject.GetComponentInChildren<SpriteRenderer>();
            if (playerSR != null)
            {
                playerSR.sortingLayerName = sortingLayerName;
            }
        }
        else
        {
            Debug.Log($"[DoorTrapController]: Trap activated, but no player was inside.");
        }

        // 3. NOW WAIT for the set duration while the active sprite is displayed
        yield return new WaitForSeconds(imageDuration);

        // 4. Reset the trap door sprite back to its original closed look
        if (trapSpriteRenderer != null && originalSprite != null)
        {
            trapSpriteRenderer.sprite = originalSprite;
        }

        isTrapRunning = false;
    }

    // --- TRIGGER DETECTION FOR AREA CHECK ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerIsInside = true;
            playerGameObject = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerIsInside = false;
            // Only clear tracking if the trap isn't already actively handling a sequence
            if (!isTrapRunning)
            {
                playerGameObject = null;
            }
        }
    }
}