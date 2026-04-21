using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Slope & Rotation")]
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float rayDistance = 0.5f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Audio")]
    [SerializeField] private AudioSource footstepSource;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveInput;
    private bool isFacingRight = true;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Prevents physics from flopping the player, but allows manual rotation
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        // 1. Ground Check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // 2. Animation Updates
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(moveInput.x));
            anim.SetBool("isGrounded", isGrounded);
        }

        // 3. Handle Slope Rotation
        HandleRotation();

        // 4. Handle Walking Sound
        HandleFootsteps();
    }

    private void FixedUpdate()
    {
        // Apply Movement
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

        // Flip Logic
        if (moveInput.x > 0 && !isFacingRight) Flip();
        else if (moveInput.x < 0 && isFacingRight) Flip();
    }

    private void HandleRotation()
    {
        if (isGrounded)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, groundLayer);

            if (hit.collider != null)
            {
                float targetAngle = Vector2.SignedAngle(Vector2.up, hit.normal);
                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            }
        }
        else
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * rotationSpeed);
        }
    }

    private void HandleFootsteps()
    {
        if (footstepSource == null) return;

        // Check if player is on ground and actively moving the joystick/keys
        bool isMoving = Mathf.Abs(moveInput.x) > 0.1f;

        if (isGrounded && isMoving)
        {
            if (!footstepSource.isPlaying)
            {
                // Resume if it was paused, otherwise start fresh
                footstepSource.UnPause();
                if (!footstepSource.isPlaying) footstepSource.Play();
            }
        }
        else
        {
            // Stop sound if jumping or standing still
            if (footstepSource.isPlaying)
            {
                footstepSource.Pause();
            }
        }
    }

    // --- Input System Callbacks ---

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            // Optional: Play a jump SFX via your AudioManager
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX("Jump");
            }
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.down * rayDistance);
        }
    }
}