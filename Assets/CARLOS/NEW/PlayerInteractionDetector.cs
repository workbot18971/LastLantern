using UnityEngine;

public class PlayerInteractionDetector : MonoBehaviour
{
    [SerializeField] private PlayerInputBroker inputBroker;

    // Reference to the specific collider you want to use
    [SerializeField] private CapsuleCollider2D playerCapsuleCollider;

    private IInteractable currentInteractable;

    private void OnEnable()
    {
        if (inputBroker != null) inputBroker.OnInteractPressed += TryInteract;
    }

    private void OnDisable()
    {
        if (inputBroker != null) inputBroker.OnInteractPressed -= TryInteract;
    }

    private void TryInteract()
    {
        currentInteractable?.Interact();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only proceed if the other object is touching our specific Capsule Collider
        if (playerCapsuleCollider != null && other.IsTouching(playerCapsuleCollider))
        {
            if (other.TryGetComponent<IInteractable>(out var interactable))
            {
                currentInteractable = interactable;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<IInteractable>(out var interactable))
        {
            if (currentInteractable == interactable)
            {
                currentInteractable = null;
            }
        }
    }
}