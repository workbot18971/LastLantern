using UnityEngine;
using UnityEngine.InputSystem;

public class TorchController : MonoBehaviour
{
    [Header("Torch Settings")]
    [SerializeField] private GameObject torchLightObject;

    private bool isTorchOn = false;

    // Input System Hook
    private void OnAbility(InputValue value)
    {
        if (value.isPressed) ToggleTorch();
    }

    void Update()
    {
        // Fallback for direct keyboard Q press
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ToggleTorch();
        }
    }

    private void ToggleTorch()
    {
        if (torchLightObject != null)
        {
            isTorchOn = !isTorchOn;
            torchLightObject.SetActive(isTorchOn);
        }
    }
}