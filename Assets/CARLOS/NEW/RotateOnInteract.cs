using System.Collections; // Required for IEnumerator (Coroutines)
using UnityEngine;

// '[RequireComponent(typeof(Collider2D))]' forces Unity to automatically add a collider 
// to this GameObject if it doesn't already have one, preventing errors.
[RequireComponent(typeof(Collider2D))]
public class RotateOnInteract : MonoBehaviour, IInteractable // Promising to implement 'IInteractable'
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationAmount = 90f; // Degrees to rotate on each click
    [SerializeField] private float duration = 0.5f;       // How long the animation takes

    private bool isRotating = false; // Flag to prevent pressing interact multiple times during rotation

    // ==========================================
    // FULFILLING THE INTERFACE CONTRACT
    // ==========================================

    // We promised to write this exact function. This is what the player triggers.
    public void Interact()
    {
        // If we are not currently in the middle of a rotation, start rotating
        if (!isRotating)
        {
            // 'StartCoroutine' is how Unity runs a function that pauses and resumes over time
            StartCoroutine(SmoothRotateRoutine());
        }
    }

    // ==========================================
    // SMOOTH ROTATION ANIMATION (Coroutine)
    // ==========================================

    // 'IEnumerator' is a type of function that can pause itself using 'yield' statements.
    private IEnumerator SmoothRotateRoutine()
    {
        isRotating = true;

        // Quaternions are how Unity handles 3D/2D rotations.
        Quaternion startRotation = transform.rotation;

        // Calculate the target rotation by multiplying our current rotation with the new angle
        Quaternion targetRotation = startRotation * Quaternion.Euler(0, 0, rotationAmount);

        float elapsed = 0f;

        // Loop runs frame-by-frame until the elapsed time meets our duration setting
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime; // Add the time that has passed since the last frame

            // Slerp (Spherical Linear Interpolation) smoothly blends between two rotations.
            // (elapsed / duration) gives us a percentage from 0 to 1 of how far along the animation is.
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, elapsed / duration);

            // This line pauses the function here, allows the rest of the game to draw this frame, 
            // and resumes right here on the very next frame.
            yield return null;
        }

        // Ensure the object snaps perfectly to the final target rotation at the end
        transform.rotation = targetRotation;

        isRotating = false; // Allow the object to be interacted with again
    }
}