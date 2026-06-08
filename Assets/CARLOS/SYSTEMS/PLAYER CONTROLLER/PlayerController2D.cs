using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Animation: Movement")]
    [SerializeField] private string idleAnim = "Idle";
    [SerializeField] private string walkAnim = "Walk";
    [SerializeField] private string talkAnim = "Talk";

    [Header("Animation: Emote 1")]
    [SerializeField] private string emote1Anim = "Emote1";
    [SerializeField] private bool loopEmote1 = false;

    [Header("Animation: Emote 2 (Smoking)")]
    [SerializeField] private string emote2Anim = "Emote2";
    [SerializeField] private string smokingWalkAnim = "SMOKINGWALK"; // Added your new animation here
    [SerializeField] private bool loopEmote2 = false;

    [Header("Animation: Emote 3")]
    [SerializeField] private string emote3Anim = "Emote3";
    [SerializeField] private bool loopEmote3 = false;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private Vector2 moveInput;
    private bool isGrounded;
    private bool isTalking = false;
    private bool isEmoting = false;
    private bool isSmoking = false; // Tracks if we are currently using the mobile smoke emote

    private string currentState;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // 1. Flip the sprite based on movement direction (Allowed while normal moving OR smoking)
        if (moveInput.x > 0 && !isTalking && (!isEmoting || isSmoking)) spriteRenderer.flipX = false;
        else if (moveInput.x < 0 && !isTalking && (!isEmoting || isSmoking)) spriteRenderer.flipX = true;

        // 2. Custom animation logic specifically for smoking while moving/idling
        if (isSmoking)
        {
            if (Mathf.Abs(moveInput.x) > 0.1f)
            {
                ChangeAnimationState(smokingWalkAnim);
            }
            else
            {
                ChangeAnimationState(emote2Anim);
            }
            return; // Skip normal animation checks since smoking overrides them
        }

        // 3. If we are playing a standard locked emote, ignore the rest of the animation logic
        if (isEmoting) return;

        // 4. Determine standard animations
        if (isTalking)
        {
            ChangeAnimationState(talkAnim);
        }
        else if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            ChangeAnimationState(walkAnim);
        }
        else
        {
            ChangeAnimationState(idleAnim);
        }
    }

    void FixedUpdate()
    {
        // Stop player if talking or doing a RESTRICTED emote. If smoking, allow movement!
        if (isTalking || (isEmoting && !isSmoking))
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    void ChangeAnimationState(string newState)
    {
        if (currentState == newState) return;

        anim.Play(newState);
        currentState = newState;
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnJump()
    {
        //     Allows jumping if you aren't emoting, OR if you are specifically smoking
        if (isGrounded && !isTalking && (!isEmoting || isSmoking))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    // --- EMOTES ---

    private void OnEmote1(InputValue value) { HandleEmoteInput(emote1Anim, loopEmote1, value.isPressed); }

    // Redirected Emote 2 to the specialized smoking handler
    private void OnEmote2(InputValue value) { HandleSmokingInput(value.isPressed); }

    private void OnEmote3(InputValue value) { HandleEmoteInput(emote3Anim, loopEmote3, value.isPressed); }

    private void HandleEmoteInput(string emoteName, bool isLooping, bool isPressed)
    {
        if (isPressed)
        {
            if (isGrounded && !isTalking && !isEmoting)
            {
                if (isLooping)
                {
                    isEmoting = true;
                    ChangeAnimationState(emoteName);
                }
                else
                {
                    StartCoroutine(EmoteRoutine(emoteName));
                }
            }
        }
        else
        {
            if (isLooping && isEmoting && currentState == emoteName)
            {
                isEmoting = false;
            }
        }
    }

    // New dedicated handler for the mobile smoking emote
    private void HandleSmokingInput(bool isPressed)
    {
        if (isPressed)
        {
            if (isGrounded && !isTalking && !isEmoting)
            {
                isSmoking = true;
                isEmoting = true; // Set this so other emotes cannot interrupt it

                if (!loopEmote2)
                {
                    StartCoroutine(SmokingRoutine());
                }
            }
        }
        else
        {
            // If button is released and it's a looping emote, cancel it safely
            if (loopEmote2 && isSmoking)
            {
                isSmoking = false;
                isEmoting = false;
            }
        }
    }

    private IEnumerator EmoteRoutine(string emoteName)
    {
        isEmoting = true;
        ChangeAnimationState(emoteName);

        yield return null;

        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        isEmoting = false;
    }

    // Dedicated coroutine timer for a non-looping smoke action
    private IEnumerator SmokingRoutine()
    {
        // Evaluate initial state to accurately grab animation length safely
        if (Mathf.Abs(moveInput.x) > 0.1f) ChangeAnimationState(smokingWalkAnim);
        else ChangeAnimationState(emote2Anim);

        yield return null;

        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        isSmoking = false;
        isEmoting = false;
    }

    // --------------

    public void ToggleTalking(bool state)
    {
        isTalking = state;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND")) isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND")) isGrounded = false;
    }
}