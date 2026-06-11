using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;    // Drag your Player here in the Inspector
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -10); // Adjust this for your preferred view
    [SerializeField] private float smoothSpeed = 0.125f; // Adjust for "snappiness" (lower is slower/smoother)

    void LateUpdate()
    {
        if (target != null)
        {
            // Calculate the desired position
            Vector3 desiredPosition = target.position + offset;

            // Smoothly interpolate between current position and desired position
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

            // Apply the position
            transform.position = smoothedPosition;
        }
    }
}