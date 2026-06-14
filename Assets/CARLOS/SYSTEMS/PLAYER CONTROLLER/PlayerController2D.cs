using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Cinemachine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Animation: Movement")]
    [SerializeField] private string idleAnim = "Idle";
    [SerializeField] private string walkAnim = "Walk";
    [SerializeField] private string talkAnim = "Talk";

    [Header("Animation: Interaction")]
    [SerializeField] private string enterDoorAnim = "EnterDoor";

    [Header("Animation: Death Settings")]
    [SerializeField] private string deathAnim = "Death";
    [SerializeField] private GameObject headPrefab;
    [SerializeField] private GameObject bodyPrefab;
    [SerializeField] private float explosionForce = 10f;

    [Header("Camera Settings")]
    [SerializeField] private CinemachineCamera vCam;

    [Header("Animation: Emotes")]
    [SerializeField] private string emote1Anim = "Emote1";
    [SerializeField] private bool loopEmote1 = false;
    [SerializeField] private string emote2Anim = "Emote2";
    [SerializeField] private string smokingWalkAnim = "SMOKINGWALK";
    [SerializeField] private bool loopEmote2 = false;
    [SerializeField] private string emote3Anim = "Emote3";
    [SerializeField] private bool loopEmote3 = false;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private Vector2 moveInput;
    private bool isGrounded;
    private bool isTalking = false;
    private bool isEmoting = false;
    private bool isSmoking = false;
    private bool isEnteringDoor = false;

    public bool isAttacking = false;

    // Tracks the door we are currently standing in front of
    private DoorInteract currentDoor;

    public bool IsDead { get; private set; } = false;
    private string currentState;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (IsDead || isEnteringDoor || isAttacking) return;

        if (moveInput.x > 0 && !isTalking && (!isEmoting || isSmoking)) spriteRenderer.flipX = false;
        else if (moveInput.x < 0 && !isTalking && (!isEmoting || isSmoking)) spriteRenderer.flipX = true;

        if (isSmoking)
        {
            if (Mathf.Abs(moveInput.x) > 0.1f) ChangeAnimationState(smokingWalkAnim);
            else ChangeAnimationState(emote2Anim);
            return;
        }

        if (isEmoting) return;

        if (isTalking) ChangeAnimationState(talkAnim);
        else if (Mathf.Abs(moveInput.x) > 0.1f) ChangeAnimationState(walkAnim);
        else ChangeAnimationState(idleAnim);
    }

    void FixedUpdate()
    {
        if (IsDead) return;

        if (isEnteringDoor || isTalking || (isEmoting && !isSmoking) || isAttacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    public void ChangeAnimationState(string newState)
    {
        if (currentState == newState) return;
        anim.Play(newState);
        currentState = newState;
    }

    private void OnMove(InputValue value)
    {
        if (isEnteringDoor || IsDead) return;
        moveInput = value.Get<Vector2>();
    }

    private void OnJump()
    {
        if (isGrounded && !isTalking && (!isEmoting || isSmoking) && !isEnteringDoor && !IsDead && !isAttacking)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    // THIS IS WHERE DOORS TRIGGER
    private void OnQuickInteract(InputValue value)
    {
        // Require the button press, require a door, require the player to be on the ground
        if (value.isPressed && currentDoor != null && isGrounded && !isEnteringDoor && !isEmoting && !IsDead && !isAttacking)
        {
            StartCoroutine(EnterDoorRoutine());
        }
    }

    private IEnumerator EnterDoorRoutine()
    {
        isEnteringDoor = true;
        moveInput = Vector2.zero;
        ChangeAnimationState(enterDoorAnim);

        yield return null;
        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        if (currentDoor.doorType == DoorInteract.DoorType.LevelExit)
        {
            if (UpgradeScreenManager.Instance != null)
            {
                UpgradeScreenManager.Instance.ShowUpgradeScreen(currentDoor.nextSceneName);
            }
            else
            {
                Debug.LogError("UpgradeScreenManager missing in scene! UI will not open.");
                isEnteringDoor = false;
                ChangeAnimationState(idleAnim);
            }
        }
        else if (currentDoor.doorType == DoorInteract.DoorType.LocalTeleport)
        {
            if (currentDoor.destination != null)
            {
                transform.position = currentDoor.destination.position;
            }
            isEnteringDoor = false;
            ChangeAnimationState(idleAnim);
        }
    }

    // EMOTE & DEATH ROUTINES
    private void OnEmote1(InputValue value) { HandleEmoteInput(emote1Anim, loopEmote1, value.isPressed); }
    private void OnEmote2(InputValue value) { HandleSmokingInput(value.isPressed); }
    private void OnEmote3(InputValue value) { HandleEmoteInput(emote3Anim, loopEmote3, value.isPressed); }

    public void TriggerDeath()
    {
        if (IsDead) return;
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        IsDead = true;
        moveInput = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        ChangeAnimationState(deathAnim);

        if (headPrefab != null)
        {
            GameObject spawnedHead = Instantiate(headPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
            Rigidbody2D headRb = spawnedHead.GetComponent<Rigidbody2D>();
            if (headRb != null)
            {
                Vector2 headForce = new Vector2(Random.Range(-0.6f, 0.6f), 1f).normalized * explosionForce;
                headRb.AddForce(headForce, ForceMode2D.Impulse);
                headRb.AddTorque(Random.Range(-15f, 15f));
            }
            if (vCam != null) vCam.Follow = spawnedHead.transform;
        }

        yield return null;
        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        spriteRenderer.enabled = false;
        GetComponent<Collider2D>().enabled = false;

        if (bodyPrefab != null)
        {
            GameObject spawnedBody = Instantiate(bodyPrefab, transform.position, Quaternion.identity);
            Rigidbody2D bodyRb = spawnedBody.GetComponent<Rigidbody2D>();
            if (bodyRb != null)
            {
                Vector2 bodyForce = new Vector2(spriteRenderer.flipX ? 1f : -1f, 0.2f).normalized * (explosionForce * 0.3f);
                bodyRb.AddForce(bodyForce, ForceMode2D.Impulse);
            }
        }
    }

    private void HandleEmoteInput(string emoteName, bool isLooping, bool isPressed)
    {
        if (isPressed && isGrounded && !isTalking && !isEmoting && !isEnteringDoor && !IsDead && !isAttacking)
        {
            if (isLooping)
            {
                isEmoting = true;
                ChangeAnimationState(emoteName);
            }
            else StartCoroutine(EmoteRoutine(emoteName));
        }
        else if (!isPressed && isLooping && isEmoting && currentState == emoteName) isEmoting = false;
    }

    private void HandleSmokingInput(bool isPressed)
    {
        if (isPressed && isGrounded && !isTalking && !isEmoting && !isEnteringDoor && !IsDead && !isAttacking)
        {
            isSmoking = true;
            isEmoting = true;
            if (!loopEmote2) StartCoroutine(SmokingRoutine());
        }
        else if (!isPressed && loopEmote2 && isSmoking)
        {
            isSmoking = false;
            isEmoting = false;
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

    private IEnumerator SmokingRoutine()
    {
        if (Mathf.Abs(moveInput.x) > 0.1f) ChangeAnimationState(smokingWalkAnim);
        else ChangeAnimationState(emote2Anim);

        yield return null;
        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        isSmoking = false;
        isEmoting = false;
    }

    public void ToggleTalking(bool state) { isTalking = state; }

    // CRITICAL PHYSICS TRIGGERS
    private void OnCollisionEnter2D(Collision2D collision) { if (collision.gameObject.CompareTag("GROUND")) isGrounded = true; }
    private void OnCollisionExit2D(Collision2D collision) { if (collision.gameObject.CompareTag("GROUND")) isGrounded = false; }
    private void OnTriggerEnter2D(Collider2D collision) { if (collision.CompareTag("Door")) currentDoor = collision.GetComponent<DoorInteract>(); }
    private void OnTriggerExit2D(Collider2D collision) { if (collision.CompareTag("Door")) currentDoor = null; }
}