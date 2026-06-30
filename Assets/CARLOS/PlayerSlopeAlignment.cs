using UnityEngine;

public class PlayerSlopeAlignment : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float rayDistance = 1.0f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Ground Detection (Optional)")]
    [Tooltip("If left empty, the script will use the player's main position for the raycast.")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;

    private void Update()
    {
        AlignToSlope();
    }

    private void AlignToSlope()
    {
        bool grounded = IsGrounded();

        if (grounded)
        {
            // Determine starting point for the raycast
            Vector3 origin = groundCheck != null ? groundCheck.position : transform.position;

            // Cast a ray downwards to find the ground normal
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayDistance, groundLayer);

            if (hit.collider != null)
            {
                // Calculate the angle based on the ground normal
                float targetAngle = Vector2.SignedAngle(Vector2.up, hit.normal);
                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

                // Smoothly rotate towards the slope angle
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
        else
        {
            // Smoothly return to upright rotation when in the air
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * rotationSpeed);
        }
    }

    private bool IsGrounded()
    {
        if (groundCheck == null)
        {
            // Fallback ground check if no ground check transform is assigned
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, groundLayer);
            return hit.collider != null;
        }

        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = groundCheck != null ? groundCheck.position : transform.position;

        // Draw ground check sphere if assigned
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        // Draw the slope detection raycast
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + Vector3.down * rayDistance);
    }
}