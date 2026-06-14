using UnityEngine;
using UnityEngine.InputSystem;

public class TorchController : MonoBehaviour
{
    [Header("Torch Settings")]
    [SerializeField] private GameObject torchLightObject; // Drag your child light object here

    private bool isTorchOn = false;

    // Triggered by a "ToggleTorch" input action (e.g., pressing 'F')
    private void OnToggleTorch(InputValue value)
    {
        if (value.isPressed && torchLightObject != null)
        {
            isTorchOn = !isTorchOn;
            torchLightObject.SetActive(isTorchOn);
        }
    }

    // Fallback if you haven't set up the Input System action yet
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (torchLightObject != null)
            {
                isTorchOn = !isTorchOn;
                torchLightObject.SetActive(isTorchOn);
            }
        }
    }
}