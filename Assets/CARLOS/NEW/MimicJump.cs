using UnityEngine;

// Ensures this object has a Rigidbody2D component so physics and gravity work on it
[RequireComponent(typeof(Rigidbody2D))]
public class MimicJump : MonoBehaviour
{
    [Header("Input Source")]
    [SerializeField] private PlayerInputBroker inputBroker; // Reference to the Player's input broker

    [Header("Jump Physics")]
    [SerializeField] private float jumpForce = 8f;

    private Rigidbody2D rb;

    private void Awake()
    {
        // Cache the Rigidbody2D reference at the very start so we don't have to search for it later
        rb = GetComponent<Rigidbody2D>();
    }

    // ==========================================
    // GLOBAL INPUT SUBSCRIPTION
    // ==========================================

    private void OnEnable()
    {
        if (inputBroker != null)
        {
            // Subscribe to the global Jump event. 
            // Whenever the player presses jump, our 'PerformJump' function will run.
            inputBroker.OnJumpPressed += PerformJump;
        }
    }

    private void OnDisable()
    {
        if (inputBroker != null)
        {
            // Always unsubscribe to keep things clean and prevent bugs
            inputBroker.OnJumpPressed -= PerformJump;
        }
    }

    // ==========================================
    // MOVEMENT PHYSICS
    // ==========================================

    private void PerformJump()
    {
        if (rb != null)
        {
            // Directly set the vertical velocity (Y axis) of the object to push it upward.
            // We keep the horizontal velocity (X axis) exactly the same so we don't disrupt current sideways movement.
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}