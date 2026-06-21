using System;
using UnityEngine;

public class PlayerTrapRevealAbility : PlayerAbility
{
    public static event Action<bool> OnTrapRevealToggled;

    private bool isRevealingTraps = false;

    protected override void OnDisable()
    {
        // Call base to handle input unsubscribing
        base.OnDisable();

        // Turn off trap highlights if the ability is unequipped or disabled
        isRevealingTraps = false;
        OnTrapRevealToggled?.Invoke(false);
    }

    protected override void PerformAbilityEffect()
    {
        isRevealingTraps = !isRevealingTraps;
        OnTrapRevealToggled?.Invoke(isRevealingTraps);
    }
}