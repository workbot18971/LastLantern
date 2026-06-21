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

    public void Interact()
    {
        if (isTransitioning) return;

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