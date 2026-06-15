using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController2D))] // Automatically adds the controller if missing
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    private PlayerController2D controller;

    // Public property to read current health from other scripts (like UI)
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        // Cache the controller in Awake to avoid timing issues
        controller = GetComponent<PlayerController2D>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        // Safe check for testing. Keyboard.current can be null on non-PC platforms.
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            TakeDamage(100);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (controller == null) return;
        if (controller.IsDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"Player took {damageAmount} damage! Current Health: {currentHealth}");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            controller.TriggerDeath(); // Tell the controller to play the death sequence
        }
    }

    public void Heal(int healAmount)
    {
        if (controller != null && controller.IsDead) return;

        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        Debug.Log($"Player healed! Current Health: {currentHealth}");
    }
}