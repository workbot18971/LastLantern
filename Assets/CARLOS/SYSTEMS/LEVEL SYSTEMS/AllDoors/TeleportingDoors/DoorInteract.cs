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
        if (isTransitioning) return;

        StartCoroutine(TransitionSequence());
    }

    private IEnumerator TransitionSequence()
    {
        isTransitioning = true;

        // 1. Play the animation
        if (doorAnimator != null && !string.IsNullOrEmpty(animationTriggerName))
        {
            doorAnimator.SetTrigger(animationTriggerName);
        }

        if (playerInside != null && playerInside.TryGetComponent<Animator>(out var playerAnim))
        {
            playerAnim.SetTrigger("EnterDoor");
        }

        // 2. Wait for the designated delay
        yield return new WaitForSeconds(transitionDelay);

        // 3. Perform the door action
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
            // If the Upgrade Screen Manager is active in the scene, hand over control to it
            if (UpgradeScreenManager.Instance != null)
            {
                Debug.Log($"[Door] Level exit triggered. Showing Upgrade Screen before loading: {nextSceneName}");
                UpgradeScreenManager.Instance.ShowUpgradeScreen(nextSceneName);
            }
            else
            {
                // Fallback to direct scene loading if the Upgrade Screen Manager is missing
                Debug.LogWarning($"[Door] UpgradeScreenManager.Instance is missing. Defaulting to direct load for: {nextSceneName}");
                SceneManager.LoadScene(nextSceneName);
            }
        }
        else
        {
            Debug.LogWarning($"[Door] {gameObject.name} is set to LevelExit, but nextSceneName is empty.");
        }
    }
}