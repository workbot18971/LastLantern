using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputBroker : MonoBehaviour
{
    // ==========================================
    // PROPERTIES (Continuous Data)
    // ==========================================
    public Vector2 MoveInput { get; private set; }
    public bool IsJumpHeld { get; private set; }

    // ==========================================
    // EVENTS (One-Shot Notifications)
    // ==========================================
    public event Action OnJumpPressed;
    public event Action OnJumpReleased;
    public event Action OnInteractPressed;
    public event Action OnAbilityPressed;
    public event Action OnHitPressed;
    public event Action OnEmotePressed;
    public event Action OnExecutePressed;
    public event Action OnEscapePressed; // <-- NEW: Added for menu toggle

    // ==========================================
    // UNITY EVENT RECEIVERS
    // ==========================================

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    public void OnJumpInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsJumpHeld = true;
            OnJumpPressed?.Invoke();
        }
        else if (context.canceled)
        {
            IsJumpHeld = false;
            OnJumpReleased?.Invoke();
        }
    }

    public void OnInteractInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnInteractPressed?.Invoke();
        }
    }

    public void OnExecuteInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnExecutePressed?.Invoke();
        }
    }

    public void OnAbilityInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnAbilityPressed?.Invoke();
        }
    }

    public void OnHitInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnHitPressed?.Invoke();
        }
    }

    public void OnEmoteInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnEmotePressed?.Invoke();
        }
    }

    // <-- NEW: Link this to your "Escape" action in both Action Maps within the PlayerInput component
    public void OnEscapeInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnEscapePressed?.Invoke();
        }
    }
}