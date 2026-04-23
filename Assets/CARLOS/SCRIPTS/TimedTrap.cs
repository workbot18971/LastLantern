using UnityEngine;
using System.Collections;

public class TimedTrap : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float delayBeforeActivation = 3f;
    [SerializeField] private string animationTriggerName = "Activate";

    [Header("References")]
    [SerializeField] private GameObject platformToDisable;
    [SerializeField] private Animator trapAnimator;

    private Coroutine activationRoutine;

    // This will be called by the Platform child script
    public void PlayerEnteredPlatform()
    {
        if (activationRoutine == null)
        {
            activationRoutine = StartCoroutine(TrapSequence());
        }
    }

    public void PlayerLeftPlatform()
    {
        if (activationRoutine != null)
        {
            StopCoroutine(activationRoutine);
            activationRoutine = null;
            Debug.Log("Player left! Trap reset.");
        }
    }

    private IEnumerator TrapSequence()
    {
        yield return new WaitForSeconds(delayBeforeActivation);

        // 1. Fire the animation
        if (trapAnimator != null)
        {
            trapAnimator.SetTrigger(animationTriggerName);
        }

        // The platform is disabled once the trap fires
       // if (platformToDisable != null)
       // {
        //    platformToDisable.SetActive(false);
       // }
    }

    // You can call this from an Animation Event at the end of your clip 
    // if you want to delay disabling the platform until the very end.
    public void FinalizeTrap()
    {
        if (platformToDisable != null) platformToDisable.SetActive(false);
    }
}