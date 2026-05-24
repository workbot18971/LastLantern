using UnityEngine;
using UnityEngine.InputSystem;

public class TrapDebugger : MonoBehaviour
{
    [Header("Debug & Testing")]
    [Tooltip("Turn this on to allow activating this specific trap from anywhere using the Debug Key below.")]
    [SerializeField] private bool enableDebugTesting = true;

    [Tooltip("The key used to force-trigger the trap if testing is enabled.")]
    [SerializeField] private Key debugKey = Key.T;

    [Header("Configuration")]
    [Tooltip("The exact name of the method to trigger inside the trap script.")]
    [SerializeField] private string targetMethodName = "TriggerTrapRemotely";

    void Update()
    {
        if (!enableDebugTesting) return;

        // Check if the assigned debug key was pressed this frame
        if (Keyboard.current != null && Keyboard.current[debugKey].wasPressedThisFrame)
        {
            Debug.Log($"[TrapDebugger] on '{gameObject.name}': Debug key '{debugKey}' pressed! Sending execution signal.", this);

            // SendMessage calls the method on ANY script attached to this exact GameObject.
            // Don'tRequireReceiver prevents errors if the script isn't found.
            SendMessage(targetMethodName, SendMessageOptions.DontRequireReceiver);
        }
    }
}