using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Animator), typeof(PlayerController2D))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private string attackAnim = "Attack";
    [SerializeField] private float attackCooldown = 0.5f;

    private Animator anim;
    private PlayerController2D playerController;
    private float nextAttackTime = 0f;

    // Cache the animation hash for performance
    private int attackAnimHash;

    void Start()
    {
        anim = GetComponent<Animator>();
        playerController = GetComponent<PlayerController2D>();

        // Convert the string to an integer hash
        attackAnimHash = Animator.StringToHash(attackAnim);
    }

    // Invoke Unity Event Hook (Assign this in your PlayerInput Component UI)
    public void OnAbility(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            AttemptAttack();
        }
    }

    void Update()
    {
        // Fallback for direct keyboard Q press
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            AttemptAttack();
        }
    }

    private void AttemptAttack()
    {
        if (playerController == null) return;
        if (playerController.IsDead) return;

        // Ensure we aren't already performing exclusive actions
        if (Time.time < nextAttackTime ||
            playerController.IsAttacking ||
            playerController.IsPushing ||
            playerController.IsGrabbing)
        {
            return;
        }

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        playerController.IsAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        // Command the PlayerController to run the attack animation
      //  playerController.ChangeAnimationState(attackAnimHash);

        // Wait a frame to let the animator transition and capture the new state length
        yield return null;
        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        playerController.IsAttacking = false;
    }
}