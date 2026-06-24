using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputBroker inputBroker;

    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("UI Settings (Damage Stacks)")]
    [Tooltip("Drag the 4 Image components from your Canvas Hierarchy here.")]
    [SerializeField] private Image[] healthImageSlots = new Image[4];

    [Tooltip("Drag the 4 Sprites from your Project folder here (index 0 is 75 HP, index 3 is 0 HP).")]
    [SerializeField] private Sprite[] healthSprites = new Sprite[4];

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
        UpdateHealthUI();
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
        TakeDamage(25);
    }

    public void TakeDamage(int damageAmount)
    {
        if (IsDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(currentHealth, 0); // Keep health from going below 0
        Debug.Log($"Player took {damageAmount} damage! Current Health: {currentHealth}");

        OnDamageTaken?.Invoke(damageAmount);
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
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
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        // Calculate the amount of health lost
        int lostHealth = maxHealth - currentHealth;

        // Calculate how many stacks should be visible based on lost health (integer division)
        // 0 lost (100 HP) -> 0 stacks
        // 25 lost (75 HP)  -> 1 stack
        // 50 lost (50 HP)  -> 2 stacks
        // 75 lost (25 HP)  -> 3 stacks
        // 100 lost (0 HP)  -> 4 stacks
        int activeStacks = Mathf.Clamp(lostHealth / 25, 0, 4);

        for (int i = 0; i < healthImageSlots.Length; i++)
        {
            if (healthImageSlots[i] == null) continue;

            if (i < activeStacks)
            {
                // Enable the UI image slot for this damage level
                healthImageSlots[i].gameObject.SetActive(true);

                // Assign the corresponding sprite if assigned in the Inspector
                if (healthSprites != null && i < healthSprites.Length && healthSprites[i] != null)
                {
                    healthImageSlots[i].sprite = healthSprites[i];
                }
            }
            else
            {
                // Disable/Hide the slot if we haven't taken enough damage yet
                healthImageSlots[i].gameObject.SetActive(false);
            }
        }
    }
}