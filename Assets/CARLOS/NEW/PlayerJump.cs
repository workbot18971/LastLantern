using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private float jumpForce = 10f;

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnJumpPressed += HandleJump;
            inputBroker.OnJumpReleased += HandleJumpRelease;
        }
    }

    private void OnDisable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnJumpPressed -= HandleJump;
            inputBroker.OnJumpReleased -= HandleJumpRelease;
        }
    }

    private void HandleJump()
    {
        // Only allow jumping if the player is grounded
        if (IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void HandleJumpRelease()
    {
        if (rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }

    private bool IsGrounded()
    {
        if (groundCheck == null) return false;

        // Checks if the ground check position overlaps with anything on the specified ground layer
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    // Draws the ground check circle in the scene view to help you position it
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}