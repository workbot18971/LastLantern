using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputBroker inputBroker;

    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    // Decoupled state properties
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead { get; private set; }

    // Events to notify other components (such as UI, animations, or sound managers)
    public event Action OnDeath;
    public event Action<int> OnDamageTaken;
    public event Action<int> OnHealed;

    private void Awake()
    {
        if (inputBroker == null)
        {
            inputBroker = GetComponent<PlayerInputBroker>();
        }
    }

    private void Start()
    {
        currentHealth = maxHealth;
        IsDead = false;
    }

    private void OnEnable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnHitPressed += HandleTestDamage;
        }
    }

    private void OnDisable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnHitPressed -= HandleTestDamage;
        }
    }

    private void HandleTestDamage()
    {
        // Debug test damage action mapped via the Input Broker
        TakeDamage(100);
    }

    public void TakeDamage(int damageAmount)
    {
        if (IsDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"Player took {damageAmount} damage! Current Health: {currentHealth}");

        OnDamageTaken?.Invoke(damageAmount);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            IsDead = true;
            OnDeath?.Invoke();
            Debug.Log("Player has died.");
        }
    }

    public void Heal(int healAmount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        Debug.Log($"Player healed! Current Health: {currentHealth}");

        OnHealed?.Invoke(healAmount);
    }
}