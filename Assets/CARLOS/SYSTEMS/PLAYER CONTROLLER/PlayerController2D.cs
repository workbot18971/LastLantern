/*
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using System.Collections;
using System.Collections.Generic;

public enum PlayerState
{
    Idle,
    Walk,
    Jump,
    Smoke,
    SmokeWalk,
    Death,
    Push,
    Grab,
    GrabWalk,
    Attack, // Added Attack State
    Emote1,
    Emote2,
    Emote3,
    Custom1,
    Custom2
}

public enum AbilityType
{
    None,
    Attack,
    ToggleLight,
    SpotTraps
}

[System.Serializable]
public class StateSettings
{
    public PlayerState state;
    public string animationName;
    public float crossfadeDuration = 0.1f;

    [Header("Permissions & Physics")]
    public bool allowFlip = true;
    public bool allowJump = true;
    [Range(0f, 2f)] public float speedMultiplier = 1.0f;

    [HideInInspector] public int animHash;
    [HideInInspector] public bool customIsActive;
}

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Interact Settings")]
    [SerializeField] private InteractionZone interactionZone;
    [SerializeField] private float pushForce = 8f;
    [SerializeField] private float pushRecoilForce = 12f; // Increased default recoil force
    [SerializeField] private float pushDuration = 0.2f;   // Added configurable push lock-out time

    [Header("Action Switches (Toggle On/Off per Player)")]
    [SerializeField] private bool canJump = true;
    [SerializeField] private bool canSmoke = true;
    [SerializeField] private bool canPushAndGrab = true;

    [Header("Ability System")]
    [SerializeField] private AbilityType chosenAbility = AbilityType.None;

    [Header("Ability 1: Attack Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackDuration = 0.35f;

    [Header("Ability 2: Light Settings")]
    [SerializeField] private GameObject playerLightObject;

    [Header("Ability 3: Spot Traps Settings")]
    [SerializeField] private float trapSpotRadius = 8f;
    [SerializeField] private LayerMask trapLayer;
    [Range(0f, 1f)][SerializeField] private float globalLightThreshold = 0.1f;
    // You can set this float from your global light manager (e.g., URP Light2D intensity)
    public float currentGlobalLightIntensity = 1.0f;

    [Header("State Priority (Drag & Drop to Rearrange!)")]
    [SerializeField]
    private List<PlayerState> statePriority = new List<PlayerState>()
    {
        PlayerState.Death,
        PlayerState.Attack, // Prioritize attack over movement/emotes
        PlayerState.Push,
        PlayerState.GrabWalk,
        PlayerState.Grab,
        PlayerState.SmokeWalk,
        PlayerState.Smoke,
        PlayerState.Jump,
        PlayerState.Emote1,
        PlayerState.Emote2,
        PlayerState.Emote3,
        PlayerState.Walk,
        PlayerState.Idle
    };

    [Header("Animation Configurations")]
    [SerializeField]
    private List<StateSettings> stateSettings = new List<StateSettings>()
    {
        new StateSettings { state = PlayerState.Death, animationName = "Death", allowFlip = false, allowJump = false, speedMultiplier = 0f },
        new StateSettings { state = PlayerState.Attack, animationName = "Attack", allowFlip = false, allowJump = false, speedMultiplier = 0f },
        new StateSettings { state = PlayerState.Push, animationName = "Push", allowFlip = false, allowJump = false, speedMultiplier = 0f },
        new StateSettings { state = PlayerState.GrabWalk, animationName = "GrabWalk", allowFlip = false, allowJump = false, speedMultiplier = 0.4f },
        new StateSettings { state = PlayerState.Grab, animationName = "Grab", allowFlip = false, allowJump = false, speedMultiplier = 0.4f },
        new StateSettings { state = PlayerState.SmokeWalk, animationName = "SmokeWalk", allowFlip = true, allowJump = false, speedMultiplier = 0.5f },
        new StateSettings { state = PlayerState.Smoke, animationName = "Smoke", allowFlip = false, allowJump = false, speedMultiplier = 0f },
        new StateSettings { state = PlayerState.Jump, animationName = "Jump", allowFlip = true, allowJump = false, speedMultiplier = 1f },
        new StateSettings { state = PlayerState.Emote1, animationName = "Emote1", allowFlip = false, allowJump = false, speedMultiplier = 0f },
        new StateSettings { state = PlayerState.Emote2, animationName = "Emote2", allowFlip = false, allowJump = false, speedMultiplier = 0f },
        new StateSettings { state = PlayerState.Emote3, animationName = "Emote3", allowFlip = false, allowJump = false, speedMultiplier = 0f },
        new StateSettings { state = PlayerState.Walk, animationName = "Walk", allowFlip = true, allowJump = true, speedMultiplier = 1f },
        new StateSettings { state = PlayerState.Idle, animationName = "Idle", allowFlip = true, allowJump = true, speedMultiplier = 1f }
    };

    // Components
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;

    // Public Properties
    public bool IsGrounded { get; private set; }
    public bool IsAttacking { get; set; } = false;
    public bool IsSmoking { get; set; }
    public bool IsDead { get; set; } = false;
    public bool IsPushing { get; set; } = false;
    public bool IsGrabbing { get; set; } = false;
    public bool IsEmoting1 { get; private set; } = false;
    public bool IsEmoting2 { get; private set; } = false;
    public bool IsEmoting3 { get; private set; } = false;

    // Stubs
    public bool IsPushingWall { get; set; } = false;
    public bool IsGrabbingWall { get; set; } = false;

    // State Tracking & Optimization Map
    private Vector2 moveInput;
    private Coroutine pushRoutine;
    private Coroutine attackRoutine;
    private Rigidbody2D grabbedRB;
    private RigidbodyConstraints2D originalConstraints;
    private float originalScaleX;
    private int currentStateHash;

    private Dictionary<PlayerState, StateSettings> settingsMap = new Dictionary<PlayerState, StateSettings>();
    private StateSettings defaultSettings;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();

        defaultSettings = new StateSettings { allowFlip = true, allowJump = true, speedMultiplier = 1.0f };

        foreach (var settings in stateSettings)
        {
            if (!string.IsNullOrEmpty(settings.animationName))
            {
                settings.animHash = Animator.StringToHash(settings.animationName);
            }

            if (!settingsMap.ContainsKey(settings.state))
            {
                settingsMap.Add(settings.state, settings);
            }
        }

        originalScaleX = Mathf.Abs(transform.localScale.x);

        // Turn off light by default if it starts active
        if (playerLightObject != null && chosenAbility == AbilityType.ToggleLight)
        {
            playerLightObject.SetActive(false);
        }
    }

    private void Update()
    {
        // 1. Determine active state and play current animation first
        PlayerState activeState = DetermineActiveState();
        StateSettings activeSettings = GetSettings(activeState);
        ChangeAnimationState(activeSettings);

        // 2. Stop executing physics/input updates if the player is dead
        if (IsDead) return;

        // 3. Handle Flip Behavior
        if (moveInput.x != 0 && activeSettings.allowFlip && !IsAttacking)
        {
            float targetScaleX = (moveInput.x < 0) ? -originalScaleX : originalScaleX;
            transform.localScale = new Vector3(targetScaleX, transform.localScale.y, transform.localScale.z);
        }

        // 4. Passive Ability Check: Spot Traps
        if (chosenAbility == AbilityType.SpotTraps)
        {
            HandleSpotTrapsPassive();
        }
    }

    private void FixedUpdate()
    {
        IsGrounded = CheckGrounded();

        if (IsDead || IsAttacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        // Let physical forces (like recoil) act on the player during the push duration.
        if (IsPushing)
        {
            return;
        }

        PlayerState activeState = DetermineActiveState();
        StateSettings activeSettings = GetSettings(activeState);

        rb.linearVelocity = new Vector2(moveInput.x * (moveSpeed * activeSettings.speedMultiplier), rb.linearVelocity.y);

        if (IsGrabbing && grabbedRB != null)
        {
            grabbedRB.linearVelocity = new Vector2(rb.linearVelocity.x, grabbedRB.linearVelocity.y);
        }
    }

    // =========================================================================
    // STATE ENGINE LOGIC
    // =========================================================================

    private PlayerState DetermineActiveState()
    {
        for (int i = 0; i < statePriority.Count; i++)
        {
            PlayerState state = statePriority[i];
            if (CheckStateCondition(state))
            {
                return state;
            }
        }
        return PlayerState.Idle;
    }

    private bool CheckStateCondition(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.Death:
                return IsDead;
            case PlayerState.Attack:
                return IsAttacking;
            case PlayerState.Push:
                return IsPushing;
            case PlayerState.GrabWalk:
                return IsGrabbing && IsMoving();
            case PlayerState.Grab:
                return IsGrabbing;
            case PlayerState.SmokeWalk:
                return IsSmoking && IsMoving();
            case PlayerState.Smoke:
                return IsSmoking;
            case PlayerState.Jump:
                return !IsGrounded;
            case PlayerState.Emote1:
                return IsEmoting1;
            case PlayerState.Emote2:
                return IsEmoting2;
            case PlayerState.Emote3:
                return IsEmoting3;
            case PlayerState.Walk:
                return IsMoving();
            case PlayerState.Custom1:
                return GetCustomIsActive(PlayerState.Custom1);
            case PlayerState.Custom2:
                return GetCustomIsActive(PlayerState.Custom2);
            case PlayerState.Idle:
            default:
                return true;
        }
    }

    private bool IsMoving() => Mathf.Abs(moveInput.x) > 0.1f;

    private StateSettings GetSettings(PlayerState state)
    {
        if (settingsMap.TryGetValue(state, out StateSettings settings))
        {
            return settings;
        }
        return defaultSettings;
    }

    private bool GetCustomIsActive(PlayerState state)
    {
        if (settingsMap.TryGetValue(state, out StateSettings settings))
        {
            return settings.customIsActive;
        }
        return false;
    }

    public void SetCustomStateActive(PlayerState state, bool active)
    {
        if (settingsMap.TryGetValue(state, out StateSettings settings))
        {
            settings.customIsActive = active;
        }
        else
        {
            Debug.LogWarning($"No settings found for state '{state}'. Make sure it is added to the Animation Configurations.");
        }
    }

    private void ChangeAnimationState(StateSettings targetSettings)
    {
        if (currentStateHash == targetSettings.animHash) return;

        if (anim.HasState(0, targetSettings.animHash))
        {
            anim.CrossFadeInFixedTime(targetSettings.animHash, targetSettings.crossfadeDuration);
            currentStateHash = targetSettings.animHash;
        }
        else
        {
            Debug.LogWarning($"Animation state '{targetSettings.animationName}' (hash: {targetSettings.animHash}) is missing from the Animator controller.");
        }
    }

    public void TriggerDeath()
    {
        if (IsDead) return;

        IsDead = true;
        CancelEmotes();
        moveInput = Vector2.zero;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    private void CancelEmotes()
    {
        IsEmoting1 = false;
        IsEmoting2 = false;
        IsEmoting3 = false;
    }

    // =========================================================================
    // INPUT SYSTEM EVENTS
    // =========================================================================

    public void OnMove(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        if (context.performed)
        {
            moveInput = context.ReadValue<Vector2>();
            if (IsMoving())
            {
                CancelEmotes();
            }
        }
        else if (context.canceled)
        {
            moveInput = Vector2.zero;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (IsDead || !canJump) return;

        PlayerState activeState = DetermineActiveState();
        StateSettings activeSettings = GetSettings(activeState);

        if (context.performed && IsGrounded && !IsAttacking && !IsGrabbing && activeSettings.allowJump)
        {
            CancelEmotes();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void OnSmoke(InputAction.CallbackContext context)
    {
        if (IsDead || !canSmoke) return;

        if (context.performed && IsGrounded && !IsAttacking)
        {
            CancelEmotes();
            IsSmoking = true;
        }
        else if (context.canceled)
        {
            IsSmoking = false;
        }
    }

    public void OnPushAndGrab(InputAction.CallbackContext context)
    {
        if (IsDead || !canPushAndGrab) return;

        if (context.interaction is TapInteraction)
        {
            if (context.performed)
            {
                TriggerPush();
            }
        }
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

    /// <summary>
    /// Connect this method to the "Ability" Action inside your Player Input component.
    /// </summary>
    public void OnAbility(InputAction.CallbackContext context)
    {
        if (IsDead || chosenAbility == AbilityType.None) return;

        if (context.performed)
        {
            ExecuteAbility();
        }
    }

    public void OnEmote1(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        if (context.performed && IsGrounded && !IsAttacking && !IsGrabbing && !IsPushing && !IsSmoking)
        {
            bool wasEmoting = IsEmoting1;
            CancelEmotes();
            IsEmoting1 = !wasEmoting;
        }
    }

    public void OnEmote2(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        if (context.performed && IsGrounded && !IsAttacking && !IsGrabbing && !IsPushing && !IsSmoking)
        {
            bool wasEmoting = IsEmoting2;
            CancelEmotes();
            IsEmoting2 = !wasEmoting;
        }
    }

    public void OnEmote3(InputAction.CallbackContext context)
    {
        if (IsDead) return;

        if (context.performed && IsGrounded && !IsAttacking && !IsGrabbing && !IsPushing && !IsSmoking)
        {
            bool wasEmoting = IsEmoting3;
            CancelEmotes();
            IsEmoting3 = !wasEmoting;
        }
    }

    // =========================================================================
    // ABILITIES IMPLEMENTATION
    // =========================================================================

    private void ExecuteAbility()
    {
        switch (chosenAbility)
        {
            case AbilityType.Attack:
                if (!IsAttacking && !IsGrabbing && IsGrounded)
                {
                    CancelEmotes();
                    if (attackRoutine != null) StopCoroutine(attackRoutine);
                    attackRoutine = StartCoroutine(AttackRoutine());
                }
                break;

            case AbilityType.ToggleLight:
                if (playerLightObject != null)
                {
                    playerLightObject.SetActive(!playerLightObject.activeSelf);
                }
                else
                {
                    Debug.LogWarning("Player Light Object is missing in the Inspector!");
                }
                break;

            case AbilityType.SpotTraps:
                // Passive or active utility. 
                // Currently set up to run passively in Update, but you could trigger a temporary scan pulse here instead if desired.
                break;
        }
    }

    private IEnumerator AttackRoutine()
    {
        IsAttacking = true;
        rb.linearVelocity = Vector2.zero; // Freeze horizontal movement during attack

        // Perform physical damage overlap check
        DealDamage();

        yield return new WaitForSeconds(attackDuration);
        IsAttacking = false;
        attackRoutine = null;
    }

    private void DealDamage()
    {
        if (attackPoint == null) return;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
        foreach (Collider2D enemy in hitEnemies)
        {
            // Simple damage calculation example (replace with your health script name)
            // if (enemy.TryGetComponent<EnemyHealth>(out var health)) { health.TakeDamage(attackDamage); }
            Debug.Log($"Hit enemy: {enemy.name} for {attackDamage} damage.");
        }
    }

    private void HandleSpotTrapsPassive()
    {
        // 1. Check if darkness threshold is met
        bool isDark = currentGlobalLightIntensity <= globalLightThreshold;

        // 2. Scan for traps within radius
        Collider2D[] detectedTraps = Physics2D.OverlapCircleAll(transform.position, trapSpotRadius, trapLayer);

        foreach (Collider2D trapCollider in detectedTraps)
        {
            if (trapCollider.TryGetComponent<TrapReveal>(out var trap))
            {
                // Spot traps as red when it is dark
                trap.SetHighlighted(isDark);
            }
        }
    }

    // =========================================================================
    // INTERACTION PHYSICS
    // =========================================================================

    private void TriggerPush()
    {
        CancelEmotes();
        if (pushRoutine != null) StopCoroutine(pushRoutine);
        pushRoutine = StartCoroutine(PushTimerRoutine());

        // Stop the player in their tracks immediately
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        Rigidbody2D targetRB = GetInteractableObject();

        if (targetRB != null)
        {
            float facingDir = Mathf.Sign(transform.localScale.x);

            // 1. Push the target object forward
            targetRB.AddForce(new Vector2(facingDir * pushForce, 1.5f), ForceMode2D.Impulse);

            // 2. Push the player backward (recoil force)
            rb.AddForce(new Vector2(-facingDir * pushRecoilForce, 0.5f), ForceMode2D.Impulse);
        }
    }

    private void TryGrab()
    {
        CancelEmotes();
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
        yield return new WaitForSeconds(pushDuration); // Now uses the dynamic field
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

    private void OnDrawGizmosSelected()
    {
        // Draw Attack Range
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }

        // Draw Spot Trap Radius
        if (chosenAbility == AbilityType.SpotTraps)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, trapSpotRadius);
        }
    }
}
*/