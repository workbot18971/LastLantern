using UnityEngine;

public class PlayerInteractionDetector : MonoBehaviour
{
    // A reference to our input broker so we know when the player presses 'Interact'
    [SerializeField] private PlayerInputBroker inputBroker;

    // Keeps track of the single interactable object we are currently standing near
    private IInteractable currentInteractable;

    // ==========================================
    // SUBSCRIPTION (Tuning into the radio)
    // ==========================================

    // OnEnable runs when this script/GameObject turns on
    private void OnEnable()
    {
        if (inputBroker != null)
        {
            // '+=' means: Subscribe the 'TryInteract' function to the 'OnInteractPressed' event.
            // When the broker yells "Interact Pressed!", our 'TryInteract' function will run.
            inputBroker.OnInteractPressed += TryInteract;
        }
    }

    // OnDisable runs when this script/GameObject turns off (or is destroyed)
    private void OnDisable()
    {
        if (inputBroker != null)
        // '-=' means: Unsubscribe to clean up memory and prevent errors.
        {
            inputBroker.OnInteractPressed -= TryInteract;
        }
    }

    // ==========================================
    // INTERACTION LOGIC
    // ==========================================

    private void TryInteract()
    {
        // '?.Interact()' means: "If we are standing next to an object (currentInteractable is not null),
        // run its unique 'Interact()' function."
        currentInteractable?.Interact();
    }

    // Runs automatically when the Player's trigger collider overlaps with another collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 'TryGetComponent' checks: "Does the object we ran into have a script that uses 'IInteractable'?"
        if (other.TryGetComponent<IInteractable>(out var interactable))
        {
            // If yes, we save it as our active interactable object
            currentInteractable = interactable;
        }
    }

    // Runs automatically when the Player exits/leaves the collider
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<IInteractable>(out var interactable))
        {
            // If the object we are leaving is the one we were tracking, forget it
            if (currentInteractable == interactable)
            {
                currentInteractable = null;
            }
        }
    }
}