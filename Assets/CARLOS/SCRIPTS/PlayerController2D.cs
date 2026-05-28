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

    [Header("Animation: Emote 2")]
    [SerializeField] private string emote2Anim = "Emote2";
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

    private string currentState;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // 1. Flip the sprite based on movement direction
        if (moveInput.x > 0 && !isTalking && !isEmoting) spriteRenderer.flipX = false;
        else if (moveInput.x < 0 && !isTalking && !isEmoting) spriteRenderer.flipX = true;

        // 2. If we are playing an emote, ignore the rest of the animation logic
        if (isEmoting) return;

        // 3. Determine which animation should be playing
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
        // Stop the player horizontally if they are talking or emoting (gravity still works)
        if (isTalking || isEmoting)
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
        if (isGrounded && !isTalking && !isEmoting)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    // --- EMOTES ---

    // We now accept 'InputValue' to detect both key presses and key releases
    private void OnEmote1(InputValue value) { HandleEmoteInput(emote1Anim, loopEmote1, value.isPressed); }
    private void OnEmote2(InputValue value) { HandleEmoteInput(emote2Anim, loopEmote2, value.isPressed); }
    private void OnEmote3(InputValue value) { HandleEmoteInput(emote3Anim, loopEmote3, value.isPressed); }

    private void HandleEmoteInput(string emoteName, bool isLooping, bool isPressed)
    {
        if (isPressed)
        {
            // Only start the emote if we aren't already doing something else
            if (isGrounded && !isTalking && !isEmoting)
            {
                if (isLooping)
                {
                    // For looping emotes, just lock the state and play it indefinitely
                    isEmoting = true;
                    ChangeAnimationState(emoteName);
                }
                else
                {
                    // For one-shot emotes, use the coroutine timer
                    StartCoroutine(EmoteRoutine(emoteName));
                }
            }
        }
        else
        {
            // If the key was RELEASED, and it's a looping emote that is currently playing, unlock it!
            if (isLooping && isEmoting && currentState == emoteName)
            {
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