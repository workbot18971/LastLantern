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

    // Events to notify other components
    public event Action<int, int> OnHealthChanged;
    public event Action<DeathType> OnDeath;
    public event Action OnRespawn;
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
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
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
        TakeDamage(25);
    }

    public void TakeDamage(int damageAmount)
    {
        if (IsDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(currentHealth, 0);
        Debug.Log($"Player took {damageAmount} damage! Current Health: {currentHealth}");

        OnDamageTaken?.Invoke(damageAmount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die(DeathType.StandardGib);
        }
    }

    /// <summary>
    /// Forces player death with a specific behavior (StandardGib or Pitfall).
    /// </summary>
    public void Die(DeathType deathType)
    {
        if (IsDead) return;

        IsDead = true;
        currentHealth = 0;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnDeath?.Invoke(deathType);

        Debug.Log($"[PlayerHealth] Player died. Mode: {deathType}");
    }

    /// <summary>
    /// Parameterless overload that shows up in the Unity UI Button dropdown.
    /// Finds the active LevelSpawnPoint in the scene dynamically.
    /// </summary>
    public void Respawn()
    {
        LevelSpawnPoint spawnPoint = FindAnyObjectByType<LevelSpawnPoint>();

        if (spawnPoint != null)
        {
            Respawn(spawnPoint.transform.position);
        }
        else
        {
            Debug.LogWarning("[PlayerHealth] No LevelSpawnPoint found in the current scene to respawn at.");
        }
    }

    /// <summary>
    /// Core respawn method. Restores health state, teleports the player, and notifies other components.
    /// </summary>
    public void Respawn(Vector3 respawnPosition)
    {
        IsDead = false;
        currentHealth = maxHealth;
        transform.position = respawnPosition;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnRespawn?.Invoke();

        Debug.Log("[PlayerHealth] Player successfully respawned.");
    }

    public void Heal(int healAmount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        Debug.Log($"Player healed! Current Health: {currentHealth}");

        OnHealed?.Invoke(healAmount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}