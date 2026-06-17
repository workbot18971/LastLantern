using System.Collections; // Required for IEnumerator / Coroutines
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

    [Header("Local Teleport Settings")]
    [SerializeField] private Transform destination;

    [Header("Level Exit Settings")]
    [SerializeField] private string nextSceneName;

    [Header("Detection Settings")]
    [SerializeField] private string playerTag = "Player";

    [Header("Animation Settings")]
    [Tooltip("The Animator component (either on this door, a child object, or the player).")]
    [SerializeField] private Animator doorAnimator;
    [Tooltip("The Trigger parameter name inside your Animator Controller.")]
    [SerializeField] private string animationTriggerName = "Open";
    [Tooltip("How long to wait (in seconds) for the animation to play before teleporting or changing scenes.")]
    [SerializeField] private float transitionDelay = 0.5f;

    // Keeps track of the player's root transform while they are standing in front of the door
    private Transform playerInside;
    private bool isTransitioning = false; // Prevents multiple activations during the delay

    private void Awake()
    {
        if (TryGetComponent<Collider2D>(out var col))
        {
            col.isTrigger = true;
        }

        // If no animator was assigned manually, try to find one on this object
        if (doorAnimator == null)
        {
            doorAnimator = GetComponent<Animator>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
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
        // Prevent player from triggering the door repeatedly during the transition
        if (isTransitioning) return;

        StartCoroutine(TransitionSequence());
    }

    // This Coroutine handles the timing of the animation and the actual transition
    private IEnumerator TransitionSequence()
    {
        isTransitioning = true;

        // 1. Play the animation (if an animator is set up)
        if (doorAnimator != null && !string.IsNullOrEmpty(animationTriggerName))
        {
            doorAnimator.SetTrigger(animationTriggerName);
        }

        // Optional: If you also want to trigger an animation on the Player (e.g. "EnterDoor")
        if (playerInside != null && playerInside.TryGetComponent<Animator>(out var playerAnim))
        {
            playerAnim.SetTrigger("EnterDoor");
        }

        // 2. Wait for the designated delay (gives time for the animation to play)
        yield return new WaitForSeconds(transitionDelay);

        // 3. Perform the actual door action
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
            Debug.LogWarning($"[Door] {gameObject.name} is set to LocalTeleport, but no destination Transform is assigned.");
        }
    }

    private void HandleLevelExit()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log($"[Door] Loading level: {nextSceneName}");
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning($"[Door] {gameObject.name} is set to LevelExit, but nextSceneName is empty.");
        }
    }
}