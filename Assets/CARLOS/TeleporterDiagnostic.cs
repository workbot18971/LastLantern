using UnityEngine;
using UnityEngine.InputSystem;

// Attach this to the same GameObject as Teleporter.cs.
// It will tell you exactly what's broken in the Console.
public class TeleporterDiagnostic : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("[DIAG] Script is alive on: " + gameObject.name);
        Debug.Log("[DIAG] Keyboard.current is: " + (Keyboard.current == null ? "NULL — Input System not ready" : "OK"));
    }

    private void Update()
    {
        // This logs every single frame so you know Update is running.
        // Comment it out after confirming.
        if (Time.frameCount % 60 == 0)
            Debug.Log("[DIAG] Still running. Keyboard.current: " + (Keyboard.current == null ? "NULL" : "OK"));

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            Debug.Log("[DIAG] F key detected!");
    }
}