// If you are using Unity 2023+ with Cinemachine v3, 
// you may need to use: using Unity.Cinemachine;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CameraTriggerZone : MonoBehaviour
{
    [Header("Camera Settings")]
    [Tooltip("The fixed Cinemachine camera for this zone.")]
    [SerializeField] private CinemachineCamera zoneCamera;

    [Tooltip("Priority when the player is inside the zone (should be higher than the default camera's priority).")]
    [SerializeField] private int activePriority = 20;

    [Tooltip("Priority when the player is outside the zone (should be lower than the default camera's priority).")]
    [SerializeField] private int inactivePriority = 5;

    [Header("Target Settings")]
    [Tooltip("The tag of the object that triggers the camera change.")]
    [SerializeField] private string targetTag = "Player";

    private void Start()
    {
        // Ensure the zone camera starts with the inactive priority level
        if (zoneCamera != null)
        {
            zoneCamera.Priority = inactivePriority;
        }

        // Ensure the attached collider is set as a trigger
        if (TryGetComponent<Collider2D>(out var col))
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            SetCameraPriority(activePriority);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            SetCameraPriority(inactivePriority);
        }
    }

    private void SetCameraPriority(int priority)
    {
        if (zoneCamera != null)
        {
            zoneCamera.Priority = priority;
        }
    }
}