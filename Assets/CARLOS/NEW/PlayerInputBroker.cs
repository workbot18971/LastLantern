using System; // Required for 'Action' (which we use for events)
using UnityEngine;
using UnityEngine.InputSystem; // Required to read Unity's New Input System data

public class PlayerInputBroker : MonoBehaviour
{
    // ==========================================
    // PROPERTIES (Continuous Data)
    // ==========================================

    // '{ get; private set; }' is a safety feature.
    // It means other scripts can READ these values, but only THIS script can modify them.
    // This prevents other scripts from accidentally changing the player's input data.
    public Vector2 MoveInput { get; private set; }
    public bool IsJumpHeld { get; private set; }

    // ==========================================
    // EVENTS (One-Shot Notifications)
    // ==========================================

    // Think of an 'event Action' as a radio broadcast station.
    // Other scripts can "subscribe" (tune in) to these events to know exactly when a button is pressed.
    public event Action OnJumpPressed;
    public event Action OnJumpReleased;
    public event Action OnInteractPressed;
    public event Action OnAbilityPressed;
    public event Action OnHitPressed;
    public event Action OnEmotePressed;

    // ==========================================
    // UNITY EVENT RECEIVERS
    // ==========================================
    // These functions must be linked to your PlayerInput component in the Inspector.
    // 'InputAction.CallbackContext' contains information about the state of the button.

    // 1. Handles joystick or WASD movement
    public void OnMoveInput(InputAction.CallbackContext context)
    {
        // ReadValue<Vector2>() gets the X and Y grid coordinates (e.g., X: -1 for Left, X: 1 for Right)
        MoveInput = context.ReadValue<Vector2>();
    }

    // 2. Handles Jumping (detects press down and release)
    public void OnJumpInput(InputAction.CallbackContext context)
    {
        // 'context.started' means the exact frame the key was pressed down
        if (context.started)
        {
            IsJumpHeld = true;

            // '?.Invoke()' means: "Yell out to all listening scripts that Jump was pressed."
            // The '?' is a safety check: if no scripts are listening, it does nothing instead of crashing.
            OnJumpPressed?.Invoke();
        }
        // 'context.canceled' means the exact frame the key was let go
        else if (context.canceled)
        {
            IsJumpHeld = false;
            OnJumpReleased?.Invoke();
        }
    }

    // 3. Handles Interactions (e.g., opening doors, flipping switches)
    public void OnInteractInput(InputAction.CallbackContext context)
    {
        // 'context.performed' means a standard, complete button tap occurred
        if (context.performed)
        {
            OnInteractPressed?.Invoke();
        }
    }

    // 4. Handles Abilities
    public void OnAbilityInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnAbilityPressed?.Invoke();
        }
    }

    // 5. Handles Attacks/Hits
    public void OnHitInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnHitPressed?.Invoke();
        }
    }

    // 6. Handles Emotes
    public void OnEmoteInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnEmotePressed?.Invoke();
        }
    }
}