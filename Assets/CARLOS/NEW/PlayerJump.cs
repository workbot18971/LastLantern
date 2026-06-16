using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        inputBroker.OnJumpPressed += HandleJump;
        inputBroker.OnJumpReleased += HandleJumpRelease;
    }

    private void OnDisable()
    {
        inputBroker.OnJumpPressed -= HandleJump;
        inputBroker.OnJumpReleased -= HandleJumpRelease;
    }

    private void HandleJump()
    {
        // Add upward velocity (implement your ground check logic here)
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void HandleJumpRelease()
    {
        // Variable jump height logic can go here (e.g., cutting upward velocity)
        if (rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }
}