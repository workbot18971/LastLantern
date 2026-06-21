using System.Collections;
using UnityEngine;

public class PlayerAttackAbility : PlayerAbility
{
    [Header("Attack Settings")]
    [SerializeField] private Collider2D attackCollider;
    [SerializeField] private float colliderActiveDuration = 0.2f;

    [Header("Upgrade Settings")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private float baseDamage = 10f;

    public float CurrentDamage
    {
        get
        {
            if (inventory != null)
            {
                return baseDamage * inventory.DamageMultiplier;
            }
            return baseDamage;
        }
    }

    private void Start()
    {
        if (inventory == null)
        {
            inventory = GetComponentInParent<PlayerInventory>();
        }
    }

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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!enabled) return;

        if (attackCollider != null && attackCollider.enabled)
        {
            // Query for any component implementing the IDamageable interface on the target
            IDamageable damageable = collision.GetComponent<IDamageable>();

            if (damageable != null)
            {
                // Pass 'this' as the MonoBehaviour source
                damageable.TakeDamage(CurrentDamage, this);
            }
        }
    }
}