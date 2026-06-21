using System.Collections;
using UnityEngine;

public class PlayerAbility : MonoBehaviour
{
    [Header("References")]
    [SerializeField] protected PlayerInputBroker inputBroker;
    [SerializeField] protected Animator animator;

    [Header("Ability Settings")]
    [SerializeField] protected float cooldownTime = 2f;
    [SerializeField] protected string animationTriggerName = "Ability";

    protected bool isCooldown = false;

    // Made virtual so child classes can extend subscription logic if needed
    protected virtual void OnEnable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnAbilityPressed += ActivateAbility;
        }
    }

    protected virtual void OnDisable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnAbilityPressed -= ActivateAbility;
        }
    }

    protected virtual void ActivateAbility()
    {
        if (isCooldown) return;

        // Trigger animation if specified
        if (animator != null && !string.IsNullOrEmpty(animationTriggerName))
        {
            animator.SetTrigger(animationTriggerName);
        }

        PerformAbilityEffect();

        StartCoroutine(CooldownRoutine());
    }

    // This is what child classes will override
    protected virtual void PerformAbilityEffect()
    {
        Debug.Log("Base ability effect executed.");
    }

    protected virtual IEnumerator CooldownRoutine()
    {
        isCooldown = true;
        yield return new WaitForSeconds(cooldownTime);
        isCooldown = false;
    }
}