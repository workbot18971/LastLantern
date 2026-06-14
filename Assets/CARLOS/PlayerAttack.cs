using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private string attackAnim = "Attack";
    [SerializeField] private float attackCooldown = 0.5f;

    private Animator anim;
    private PlayerController2D playerController;
    private float nextAttackTime = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
        playerController = GetComponent<PlayerController2D>();
    }

    private void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            AttemptAttack();
        }
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            AttemptAttack();
        }
    }

    private void AttemptAttack()
    {
        if (playerController != null && playerController.IsDead) return;

        // Check the controller's isAttacking bool instead of a local one
        if (Time.time < nextAttackTime || playerController.isAttacking) return;

        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        // 1. Tell the main controller we are attacking
        playerController.isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        // 2. Use the controller's method so it properly updates its 'currentState' memory
        playerController.ChangeAnimationState(attackAnim);

        yield return null;
        float animLength = anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animLength);

        // 3. Tell the controller we are done. 
        // The very next frame, PlayerController2D's Update() will automatically 
        // switch back to Idle or Walk based on your movement!
        playerController.isAttacking = false;
    }
}