using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class OneLegScript : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputBroker inputBroker;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    private Rigidbody2D rb;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (inputBroker == null)
        {
            inputBroker = GetComponent<PlayerInputBroker>();
        }
    }

    private void OnEnable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnJumpPressed += HandleJump;
        }
    }

    private void OnDisable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnJumpPressed -= HandleJump;
        }
    }

    private void Update()
    {
        if (inputBroker == null) return;

        FlipSprite();
    }

    private void FixedUpdate()
    {
        if (inputBroker == null) return;

        // AIR CONTROL: If not grounded, allow horizontal movement
        if (!isGrounded)
        {
            rb.linearVelocity = new Vector2(inputBroker.MoveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    private void HandleJump()
    {
        // Only jump if grounded
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FlipSprite()
    {
        float moveX = inputBroker.MoveInput.x;

        // Only flip if there is horizontal input
        if (moveX > 0.01f)
        {
            transform.localScale = new Vector3(1, 1, 1); // Facing Right
        }
        else if (moveX < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1); // Facing Left
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND"))
        {
            isGrounded = true;
            // Stop horizontal momentum immediately upon landing
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND"))
        {
            isGrounded = false;
        }
    }
}