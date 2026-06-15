using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float grabSpeedMultiplier = 0.4f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Interact Settings")]
    [SerializeField] private InteractionZone interactionZone;
    [SerializeField] private float pushForce = 8f;

    [Header("Animations")]
    [SerializeField] private string idleAnim = "Idle";
    [SerializeField] private string walkAnim = "Walk";
    [SerializeField] private string jumpAnim = "Jump";
    [SerializeField] private string smokeAnim = "Smoke";
    [SerializeField] private string deathAnim = "Death";
    [SerializeField] private string pushAnim = "Push";
    [SerializeField] private string grabAnim = "Grab";
    [SerializeField] private string grabWalkAnim = "GrabWalk";

    // Components
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;

    // Public Properties
    public bool IsGrounded { get; private set; }
    public bool IsAttacking { get; set; }
    public bool IsSmoking { get; set; }
    public bool IsDead { get; set; } = false;
    public bool IsPushing { get; set; } = false;
    public bool IsGrabbing { get; set; } = false;

    // Stubs
    public bool IsPushingWall { get; set; } = false;
    public bool IsGrabbingWall { get; set; } = false;

    // State Tracking
    private Vector2 moveInput;
    private Coroutine pushRoutine;
    private Rigidbody2D grabbedRB;
    private RigidbodyConstraints2D originalConstraints;
    private float originalScaleX; // Caches the starting local scale

    // Cached Animation Hashes
    private int idleHash;
    private int walkHash;
    private int jumpHash;
    private int smokeHash;
    private int deathHash;
    private int pushHash;
    private int grabHash;
    private int grabWalkHash;
    private int currentStateHash;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();

        idleHash = Animator.StringToHash(idleAnim);
        walkHash = Animator.StringToHash(walkAnim);
        jumpHash = Animator.StringToHash(jumpAnim);
        smokeHash = Animator.StringToHash(smokeAnim);
        deathHash = Animator.StringToHash(deathAnim);
        pushHash = Animator.StringToHash(pushAnim);
        grabHash = Animator.StringToHash(grabAnim);
        grabWalkHash = Animator.StringToHash(grabWalkAnim);

        // Cache the original X scale of the player (respects custom sizing)
        originalScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void Update()
    {
        if (IsDead) return;

        // 1. Flip entire Player Hierarchy
        if (moveInput.x != 0 && !IsSmoking && !IsAttacking && !IsPushing && !IsGrabbing)
        {
            // Set scale to negative on X when moving left, positive when moving right
            float targetScaleX = (moveInput.x < 0) ? -originalScaleX : originalScaleX;
            transform.localScale = new Vector3(targetScaleX, transform.localScale.y, transform.localScale.z);
        }

        if (IsAttacking) return;

        // 2. Select Animation State
        int targetStateHash = idleHash;

        if (IsSmoking)
        {
            targetStateHash = smokeHash;
        }
        else if (IsGrabbing)
        {
            if (Mathf.Abs(moveInput.x) > 0.1f)
            {
                targetStateHash = grabWalkHash;
            }
            else
            {
                targetStateHash = grabHash;
            }
        }
        else if (IsPushing)
        {
            targetStateHash = pushHash;
        }
        else if (!IsGrounded)
        {
            targetStateHash = jumpHash;
        }
        else if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            targetStateHash = walkHash;
        }

        // 3. Play animation
        ChangeAnimationState(targetStateHash);
    }

    private void FixedUpdate()
    {
        IsGrounded = CheckGrounded();

        if (IsDead)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        if (IsSmoking || IsAttacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        else if (IsGrabbing)
        {
            rb.linearVelocity = new Vector2(moveInput.x * (moveSpeed * grabSpeedMultiplier), rb.linearVelocity.y);

            if (grabbedRB != null)
            {
                grabbedRB.linearVelocity = new Vector2(rb.linearVelocity.x, grabbedRB.linearVelocity.y);
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    public void ChangeAnimationState(int newStateHash)
    {
        if (currentStateHash == newStateHash) return;

        if (anim.HasState(0, newStateHash))
        {
            anim.CrossFadeInFixedTime(newStateHash, 0.1f);
            currentStateHash = newStateHash;
        }
        else
        {
            Debug.LogWarning($"Animation state hash '{newStateHash}' is missing from the Animator.");
        }
    }

    public void TriggerDeath()
    {
        if (IsDead) return;

        IsDead = true;
        moveInput = Vector2.zero;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        ChangeAnimationState(deathHash);
    }

    // --- INPUT SYSTEM EVENTS ---

    public void OnMove(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        if (context.performed)
        {
            moveInput = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            moveInput = Vector2.zero;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        if (context.performed && IsGrounded && !IsAttacking && !IsSmoking && !IsGrabbing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void OnSmoke(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        if (context.performed && IsGrounded && !IsAttacking)
        {
            IsSmoking = true;
        }
        else if (context.canceled)
        {
            IsSmoking = false;
        }
    }

    public void OnPushAndGrab(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        // TAP = Push
        if (context.interaction is TapInteraction)
        {
            if (context.performed)
            {
                TriggerPush();
            }
        }
        // HOLD = Grab
        else if (context.interaction is HoldInteraction)
        {
            if (context.performed)
            {
                TryGrab();
            }
            else if (context.canceled)
            {
                ReleaseGrab();
            }
        }
    }

    // --- INTERACTION PHYSICS ---

    private void TriggerPush()
    {
        if (pushRoutine != null) StopCoroutine(pushRoutine);
        pushRoutine = StartCoroutine(PushTimerRoutine());

        Rigidbody2D targetRB = GetInteractableObject();

        if (targetRB != null)
        {
            // Calculate the push direction directly using localScale sign
            float facingDir = Mathf.Sign(transform.localScale.x);
            targetRB.AddForce(new Vector2(facingDir * pushForce, 1.5f), ForceMode2D.Impulse);
        }
    }

    private void TryGrab()
    {
        Rigidbody2D targetRB = GetInteractableObject();

        if (targetRB != null)
        {
            IsGrabbing = true;
            grabbedRB = targetRB;
            originalConstraints = grabbedRB.constraints;
            grabbedRB.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private void ReleaseGrab()
    {
        IsGrabbing = false;
        if (grabbedRB != null)
        {
            grabbedRB.constraints = originalConstraints;
            grabbedRB.linearVelocity = new Vector2(0f, grabbedRB.linearVelocity.y);
            grabbedRB = null;
        }
    }

    private IEnumerator PushTimerRoutine()
    {
        IsPushing = true;
        yield return new WaitForSeconds(0.4f);
        IsPushing = false;
        pushRoutine = null;
    }

    private Rigidbody2D GetInteractableObject()
    {
        if (interactionZone == null) return null;
        return interactionZone.GetNearestTarget();
    }

    private bool CheckGrounded()
    {
        if (playerCollider == null) return false;

        Bounds bounds = playerCollider.bounds;
        float checkDistance = 0.05f;

        RaycastHit2D hit = Physics2D.BoxCast(
            bounds.center,
            new Vector2(bounds.size.x * 0.9f, 0.05f),
            0f,
            Vector2.down,
            bounds.extents.y + checkDistance,
            groundLayer
        );

        return hit.collider != null;
    }
}