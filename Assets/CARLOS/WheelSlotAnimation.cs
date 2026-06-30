using UnityEngine;

public class WheelSlotAnimation : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("The main wheel controller script.")]
    [SerializeField] private SpinningWheelTrapController wheelController;

    [Tooltip("List of slot indices (0 to 7) that should trigger this animation.")]
    [SerializeField] private int[] targetSlotIndices = new int[] { 0 };

    [Header("Animation")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string animationTrigger = "PlayTrap";

    [Header("Score Settings")]
    [Tooltip("Amount of score points to add when landing on a target slot.")]
    [SerializeField] private int scorePointsToAdd = 500;

    private void OnEnable()
    {
        if (wheelController != null) wheelController.OnSpinFinished += CheckResult;
    }

    private void OnDisable()
    {
        if (wheelController != null) wheelController.OnSpinFinished -= CheckResult;
    }

    private void CheckResult(int landedIndex, string optionName)
    {
        // Check if the landed index matches any of your target slot indices
        if (IsTargetIndex(landedIndex))
        {
            // Trigger the animation
            if (targetAnimator != null)
            {
                targetAnimator.SetTrigger(animationTrigger);
            }

            // Add points to the ScoreManager if it exists in the scene
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(scorePointsToAdd);
            }
            else
            {
                Debug.LogWarning("[WheelSlotAnimation] Could not find 'ScoreManager' in the scene. Score was not added.");
            }
        }
    }

    private bool IsTargetIndex(int index)
    {
        if (targetSlotIndices == null) return false;

        for (int i = 0; i < targetSlotIndices.Length; i++)
        {
            if (targetSlotIndices[i] == index) return true;
        }
        return false;
    }
}