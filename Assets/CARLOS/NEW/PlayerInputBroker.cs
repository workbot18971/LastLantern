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
    public bool IsCastHeld { get; private set; }
    public bool IsGrabHeld { get; private set; }
    public bool IsSmokeHeld { get; private set; }
    public bool IsSuicideHeld { get; private set; } // Separate suicide hold state

    // ==========================================
    // EVENTS (One-Shot Notifications)
    // ==========================================
    public event Action OnJumpPressed;
    public event Action OnJumpReleased;
    public event Action OnInteractPressed;
    public event Action OnAbilityPressed;
    public event Action OnHitPressed;
    public event Action OnEmotePressed;            // Restored to original regular emote
    public event Action OnSuicidePressed;          // Separate suicide events
    public event Action OnSuicideReleased;
    public event Action OnExecutePressed;
    public event Action OnEscapePressed;
    public event Action OnCastPressed;
    public event Action OnCastReleased;
    public event Action OnPushPressed;
    public event Action OnGrabPressed;
    public event Action OnGrabReleased;
    public event Action OnSmokePressed;
    public event Action OnSmokeReleased;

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

    public void OnSuicideInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsSuicideHeld = true;
            OnSuicidePressed?.Invoke();
        }
        else if (context.canceled)
        {
            IsSuicideHeld = false;
            OnSuicideReleased?.Invoke();
        }
    }

    public void OnEscapeInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnEscapePressed?.Invoke();
        }
    }

    public void OnCastInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsCastHeld = true;
            OnCastPressed?.Invoke();
        }
        else if (context.canceled)
        {
            IsCastHeld = false;
            OnCastReleased?.Invoke();
        }
    }

    public void OnPushInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnPushPressed?.Invoke();
        }
    }

    public void OnGrabInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsGrabHeld = true;
            OnGrabPressed?.Invoke();
        }
        else if (context.canceled)
        {
            IsGrabHeld = false;
            OnGrabReleased?.Invoke();
        }
    }

    public void OnSmokeInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsSmokeHeld = true;
            OnSmokePressed?.Invoke();
        }
        else if (context.canceled)
        {
            IsSmokeHeld = false;
            OnSmokeReleased?.Invoke();
        }
    }
}