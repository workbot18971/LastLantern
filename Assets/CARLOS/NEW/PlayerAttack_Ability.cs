using System.Collections;
using UnityEngine;

public class PlayerAttackAbility : PlayerAbility
{
    [Header("Attack Settings")]
    [SerializeField] private Collider2D attackCollider;
    [SerializeField] private float colliderActiveDuration = 0.2f;

    protected override void OnEnable()
    {
        base.OnEnable();
        if (attackCollider != null)
        {
            attackCollider.enabled = false;
        }
    }

    protected override void PerformAbilityEffect()
    {
        if (attackCollider != null)
        {
            StartCoroutine(ActiveColliderRoutine());
        }
    }

    private IEnumerator ActiveColliderRoutine()
    {
        attackCollider.enabled = true;
        yield return new WaitForSeconds(colliderActiveDuration);
        attackCollider.enabled = false;
    }
}