using UnityEngine;
using UnityEngine.InputSystem;

public class TrapDebugger : MonoBehaviour
{
    [Header("Debug & Testing")]
    [SerializeField] private bool enableDebugTesting = true;
    [SerializeField] private Key debugKey = Key.T;

    void Update()
    {
        if (!enableDebugTesting) return;

        if (Keyboard.current != null && Keyboard.current[debugKey].wasPressedThisFrame)
        {
            Debug.Log($"[TrapDebugger] on '{gameObject.name}': Debug key '{debugKey}' pressed!");

            // Use network script if available, otherwise fall back to direct trigger
            FallingBallTrapNetwork network = GetComponent<FallingBallTrapNetwork>();
            if (network != null)
                network.TriggerTrapNetwork();
            else
                SendMessage("TriggerTrapRemotely", SendMessageOptions.DontRequireReceiver);
        }
    }
}