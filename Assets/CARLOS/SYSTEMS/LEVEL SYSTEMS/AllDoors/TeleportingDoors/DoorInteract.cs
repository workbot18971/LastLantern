using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class DoorInteract : MonoBehaviour, IInteractable
{
    public enum DoorType
    {
        LocalTeleport,
        LevelExit
    }

    [Header("Door Configuration")]
    [SerializeField] private DoorType doorType = DoorType.LocalTeleport;

    [Header("Class Restriction Settings")]
    [Tooltip("If checked, only the selected class can interact with or pass through this door.")]
    [SerializeField] private bool restrictToClass = false;
    [SerializeField] private PlayerClass allowedClass;

    [Header("Visual Settings")]
    [Tooltip("The SpriteRenderer of the door to apply the color to.")]
    [SerializeField] private SpriteRenderer doorSpriteRenderer;
    [Tooltip("The color representing this door's restricted class.")]
    [SerializeField] private Color doorColor = Color.white;

    [Header("Local Teleport Settings")]
    [SerializeField] private Transform destination;

    [Header("Level Exit Settings")]
    [SerializeField] private string nextSceneName;

    [Header("Detection Settings")]
    [SerializeField] private string playerTag = "Player";

    [Header("Animation Settings")]
    [Tooltip("The Animator component.")]
    [SerializeField] private Animator doorAnimator;
    [Tooltip("The Trigger parameter name inside your Animator Controller.")]
    [SerializeField] private string animationTriggerName = "Open";
    [Tooltip("How long to wait (in seconds) before teleporting or changing scenes.")]
    [SerializeField] private float transitionDelay = 0.5f;

    private Transform playerInside;
    private bool isTransitioning = false;

    private void Awake()
    {
        if (TryGetComponent<Collider2D>(out var col))
        {
            col.isTrigger = true;
        }

        if (doorAnimator == null)
        {
            doorAnimator = GetComponent<Animator>();
        }

        if (doorSpriteRenderer == null)
        {
            doorSpriteRenderer = GetComponent<SpriteRenderer>();
        }

        ApplyDoorColor();
    }

    private void OnValidate()
    {
        // Updates the color in the Unity Editor when values are changed
        ApplyDoorColor();
    }

    private void ApplyDoorColor()
    {
        if (doorSpriteRenderer != null)
        {
            doorSpriteRenderer.color = doorColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Transform rootTransform = other.transform.root;

            if (restrictToClass)
            {
                if (rootTransform.TryGetComponent<PlayerInventory>(out var inventory))
                {
                    if (inventory.PlayerClass == allowedClass)
                    {
                        playerInside = rootTransform;
                    }
                    else
                    {
                        Debug.Log($"[Door] Access denied. Only {allowedClass} can enter, but player is {inventory.PlayerClass}.");
                    }
                }
                else
                {
                    Debug.LogWarning($"[Door] Object with tag '{playerTag}' is missing a PlayerInventory component.");
                }
            }
            else
            {
                // No restriction, anyone can pass
                playerInside = rootTransform;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            // Only clear playerInside if the object leaving is the one currently set
            if (playerInside == other.transform.root)
            {
                playerInside = null;
            }
        }
    }

    public void Interact()
    {
        if (isTransitioning || playerInside == null) return;

        StartCoroutine(TransitionSequence());
    }

    private IEnumerator TransitionSequence()
    {
        isTransitioning = true;

        if (doorAnimator != null && !string.IsNullOrEmpty(animationTriggerName))
        {
            doorAnimator.SetTrigger(animationTriggerName);
        }

        if (playerInside != null && playerInside.TryGetComponent<Animator>(out var playerAnim))
        {
            playerAnim.SetTrigger("EnterDoor");
        }

        yield return new WaitForSeconds(transitionDelay);

        switch (doorType)
        {
            case DoorType.LocalTeleport:
                HandleLocalTeleport();
                break;

            case DoorType.LevelExit:
                HandleLevelExit();
                break;
        }

        isTransitioning = false;
    }

    private void HandleLocalTeleport()
    {
        if (playerInside != null && destination != null)
        {
            playerInside.position = destination.position;
            Physics2D.SyncTransforms();
            Debug.Log($"[Door] Local teleport successful for {playerInside.name} to {destination.name}");
        }
        else if (destination == null)
        {
            Debug.LogWarning($"[Door] {gameObject.name} is set to LocalTeleport, but no destination is assigned.");
        }
    }

    private void HandleLevelExit()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            if (UpgradeScreenManager.Instance != null && playerInside != null)
            {
                Debug.Log($"[Door] Level exit triggered by {playerInside.name}. Passing reference to UpgradeScreenManager.");
                UpgradeScreenManager.Instance.ShowUpgradeScreen(nextSceneName, playerInside.gameObject);
            }
            else if (playerInside == null)
            {
                Debug.LogWarning("[Door] Cannot exit; no player detected inside the door trigger.");
            }
            else
            {
                Debug.LogWarning($"[Door] UpgradeScreenManager is missing. Defaulting to direct load for: {nextSceneName}");
                SceneManager.LoadScene(nextSceneName);
            }
        }
        else
        {
            Debug.LogWarning($"[Door] {gameObject.name} is set to LevelExit, but nextSceneName is empty.");
        }
    }
}