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

    // Any hit or health system can read this property to apply the correct damage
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

    // Handles dealing damage directly from this script
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Only register hits if the attack collider is currently active
        if (attackCollider != null && attackCollider.enabled)
        {
            EnemyHealth enemy = collision.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(CurrentDamage);
            }
        }
    }
}