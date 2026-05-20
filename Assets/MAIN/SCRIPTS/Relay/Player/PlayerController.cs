using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;
using Unity.Cinemachine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(NetworkObject))]
public class PlayerController : NetworkBehaviour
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
    private NetworkVariable<float> netSpeed = new NetworkVariable<float>(
    0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    private NetworkVariable<bool> netIsGrounded = new NetworkVariable<bool>(
        false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    // OnNetworkSpawn fires after the NetworkObject is spawned and ownership is assigned.
    // Safer than Start() for networking — always prefer this over Start() in NetworkBehaviours.
    public override void OnNetworkSpawn()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();

        if (IsOwner)
        {
            // Only the owner gets input enabled
            if (playerInput != null)
                playerInput.enabled = true;

            CinemachineCamera cam = FindAnyObjectByType<CinemachineCamera>();
            if (cam != null)
            {
                cam.Follow = transform;
                cam.LookAt = transform;
            }
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            if (playerInput != null)
                playerInput.enabled = false;
        }
    }

    private void Update()
    {
        if (IsOwner)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            // Owner writes their state to the network variables
            netSpeed.Value = Mathf.Abs(moveInput.x);
            netIsGrounded.Value = isGrounded;

            HandleRotation();
            HandleFootsteps();
        }

        // Everyone reads from network variables to update animation
        if (anim != null)
        {
            anim.SetFloat("Speed", netSpeed.Value);
            anim.SetBool("isGrounded", netIsGrounded.Value);
        }
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);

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

        bool isMoving = Mathf.Abs(moveInput.x) > 0.1f;

        if (isGrounded && isMoving)
        {
            if (!footstepSource.isPlaying)
            {
                footstepSource.UnPause();
                if (!footstepSource.isPlaying) footstepSource.Play();
            }
        }
        else
        {
            if (footstepSource.isPlaying) footstepSource.Pause();
        }
    }

    // Input System callbacks only fire for the local player's PlayerInput component,
    // but the IsOwner guard is a safety net in case of shared prefab edge cases.
    public void OnMove(InputValue value)
    {
        if (!IsOwner) return;
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (!IsOwner) return;
        if (value.isPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX("Jump");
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