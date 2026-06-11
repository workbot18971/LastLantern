using UnityEngine;
using UnityEngine.InputSystem; // NEW: Required for the New Input System

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    private PlayerController2D controller;

    void Start()
    {
        currentHealth = maxHealth;
        controller = GetComponent<PlayerController2D>();
    }

    void Update()
    {
        // FIXED: Using the New Input System to safely check if 'K' was pressed
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            TakeDamage(100);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        // Don't take damage if already dead
        if (controller.IsDead) return;

        currentHealth -= damageAmount;
        Debug.Log("Player took damage! Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            controller.TriggerDeath(); // Tell the controller to start the death sequence
        }
    }
}