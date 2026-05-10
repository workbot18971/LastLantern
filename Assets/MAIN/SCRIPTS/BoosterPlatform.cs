using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BoosterPlatform : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float maxSpeed = 80f;

    private bool isTriggered = false;
    private float currentSpeed = 0f;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Kinematic means the platform moves via code, not gravity
        rb.bodyType = RigidbodyType2D.Kinematic;

        // This helps with physics smoothness at high speeds
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void FixedUpdate()
    {
        if (isTriggered)
        {
            // 1. Calculate the new speed
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.fixedDeltaTime);

            // 2. Move the PLATFORM upward
            rb.linearVelocity = new Vector2(0, currentSpeed);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // If the player is standing on us while we move...
        if (isTriggered && collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                // We manually set the player's upward velocity to match the platform
                // This keeps them "glued" to the surface without parenting
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, rb.linearVelocity.y);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isTriggered = true;
        }
    }
}