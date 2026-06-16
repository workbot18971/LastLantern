using System.Collections;
using UnityEngine;

public class PlayerAbility : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private Animator animator; // Can be on this object or a child

    [Header("Ability Settings")]
    [SerializeField] private float cooldownTime = 2f;

    private bool isCooldown = false;

    // ==========================================
    // SUBSCRIPTION
    // ==========================================

    private void OnEnable()
    {
        if (inputBroker != null)
        {
            // Subscribe to the Ability Pressed event
            inputBroker.OnAbilityPressed += ActivateAbility;
        }
    }

    private void OnDisable()
    {
        if (inputBroker != null)
        {
            // Unsubscribe to prevent memory leaks
            inputBroker.OnAbilityPressed -= ActivateAbility;
        }
    }

    // ==========================================
    // ABILITY LOGIC
    // ==========================================

    private void ActivateAbility()
    {
        // If the ability is currently recharging, do nothing
        if (isCooldown) return;

        // 1. Trigger the animation
        if (animator != null)
        {
            // Sets off the "Ability" trigger in your Animator Controller
            animator.SetTrigger("Ability");
        }

        // 2. Perform the actual gameplay effect
        // (E.g., Spawn a projectile, trigger a dash, deal damage, etc.)
        PerformAbilityEffect();

        // 3. Start the cooldown timer
        StartCoroutine(CooldownRoutine());
    }

    private void PerformAbilityEffect()
    {
        // You can replace this print statement with your actual ability code later
        Debug.Log("Ability activated! Running gameplay code...");
    }

    // Cooldown timer using a Coroutine
    private IEnumerator CooldownRoutine()
    {
        isCooldown = true;

        // Pause this function and wait for 'cooldownTime' seconds before continuing
        yield return new WaitForSeconds(cooldownTime);

        isCooldown = false;
    }
}