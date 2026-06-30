using System.Collections;
using UnityEngine;

public class PlayerShrinkAbility : PlayerAbility
{
    [Header("Scale Settings")]
    [SerializeField] private Vector3 normalScale = Vector3.one;
    [SerializeField] private Vector3 shrunkScale = new Vector3(0.5f, 0.5f, 0.5f);

    [Header("Timer Settings")]
    [Tooltip("If true, the player automatically expands after the duration has elapsed.")]
    [SerializeField] private bool useTimer = true;
    [SerializeField] private float shrinkDuration = 5.0f;

    private bool isShrunk = false;
    private Coroutine shrinkTimerCoroutine;

    protected override void PerformAbilityEffect()
    {
        if (isShrunk)
        {
            // If we are already shrunk and not using a timer, a manual trigger will expand us back
            if (!useTimer)
            {
                Expand();
            }
        }
        else
        {
            Shrink();

            if (useTimer)
            {
                if (shrinkTimerCoroutine != null)
                {
                    StopCoroutine(shrinkTimerCoroutine);
                }
                shrinkTimerCoroutine = StartCoroutine(ShrinkDurationRoutine());
            }
        }
    }

    private void Shrink()
    {
        isShrunk = true;
        Resize(shrunkScale);
    }

    private void Expand()
    {
        isShrunk = false;
        Resize(normalScale);
    }

    private IEnumerator ShrinkDurationRoutine()
    {
        yield return new WaitForSeconds(shrinkDuration);
        if (isShrunk)
        {
            Expand();
        }
    }

    private void Resize(Vector3 targetScale)
    {
        Vector3 currentScale = transform.localScale;

        // Calculate the unscaled distance from the pivot to the bottom of the collider/sprite
        float localBottomOffset = GetLocalBottomOffset();

        // Calculate how much the position needs to shift vertically to keep the bottom at the same height
        float yOffset = (targetScale.y - currentScale.y) * localBottomOffset;

        // Temporarily disable CharacterController if one is being used, as it can override manual position changes
        CharacterController charController = GetComponent<CharacterController>();
        if (charController != null)
        {
            charController.enabled = false;
        }

        // Apply scale and the calculated position offset simultaneously
        transform.position += new Vector3(0, yOffset, 0);
        transform.localScale = targetScale;

        if (charController != null)
        {
            charController.enabled = true;
        }
    }

    /// <summary>
    /// Calculates the local distance from the transform's pivot to the bottom of its bounds.
    /// Works with 2D Colliders, 3D Colliders, or Sprite Renderers.
    /// </summary>
    private float GetLocalBottomOffset()
    {
        // Check for 2D Collider
        var col2D = GetComponentInChildren<Collider2D>();
        if (col2D != null)
        {
            return (transform.position.y - col2D.bounds.min.y) / transform.localScale.y;
        }

        // Check for 3D Collider
        var col3D = GetComponentInChildren<Collider>();
        if (col3D != null)
        {
            return (transform.position.y - col3D.bounds.min.y) / transform.localScale.y;
        }

        // Fallback to SpriteRenderer bounds if no collider is found
        var spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            return (transform.position.y - spriteRenderer.bounds.min.y) / transform.localScale.y;
        }

        // Standard fallback if no bounds components are found
        return 0.5f;
    }
}