using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 50f;
    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    // Implementing the interface method
    public void TakeDamage(float damageAmount, MonoBehaviour source)
    {
        // Safety check: If the source is null or its script is disabled, reject the damage
        if (source == null || !source.enabled)
        {
            Debug.LogWarning($"{gameObject.name} ignored damage because the source script is disabled or missing.");
            return;
        }

        currentHealth -= damageAmount;
        Debug.Log($"{gameObject.name} took {damageAmount} damage from {source.gameObject.name}. Current Health: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log($"{gameObject.name} has died.");
        Destroy(gameObject);
    }
}