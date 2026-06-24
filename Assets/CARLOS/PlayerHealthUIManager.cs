using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerDeathHandler deathHandler;

    [Header("UI Containers")]
    [Tooltip("The parent GameObject containing all health slots. Used to hide the UI during spectator mode.")]
    [SerializeField] private GameObject healthPanelContainer;

    [Header("UI Settings (Damage Stacks)")]
    [Tooltip("Drag the 4 Image components from your Canvas Hierarchy here.")]
    [SerializeField] private Image[] healthImageSlots = new Image[4];

    [Tooltip("Drag the 4 Sprites from your Project folder here (index 0 is 75 HP, index 3 is 0 HP).")]
    [SerializeField] private Sprite[] healthSprites = new Sprite[4];

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
            playerHealth.OnRespawn += HandleRespawn;
        }

        if (deathHandler != null)
        {
            deathHandler.OnSpectatorStarted += HideHealthUI;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= HandleHealthChanged;
            playerHealth.OnRespawn -= HandleRespawn;
        }

        if (deathHandler != null)
        {
            deathHandler.OnSpectatorStarted -= HideHealthUI;
        }
    }

    private void Start()
    {
        if (playerHealth != null)
        {
            UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }
    }

    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        UpdateHealthUI(currentHealth, maxHealth);
    }

    private void HideHealthUI()
    {
        // Hide only when spectator mode explicitly starts
        if (healthPanelContainer != null)
        {
            healthPanelContainer.SetActive(false);
        }
    }

    private void HandleRespawn()
    {
        // Restore the health panel on respawn
        if (healthPanelContainer != null)
        {
            healthPanelContainer.SetActive(true);
        }

        if (playerHealth != null)
        {
            UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }
    }

    private void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        int lostHealth = maxHealth - currentHealth;
        int activeStacks = Mathf.Clamp(lostHealth / 25, 0, 4);

        for (int i = 0; i < healthImageSlots.Length; i++)
        {
            if (healthImageSlots[i] == null) continue;

            if (i < activeStacks)
            {
                healthImageSlots[i].gameObject.SetActive(true);

                if (healthSprites != null && i < healthSprites.Length && healthSprites[i] != null)
                {
                    healthImageSlots[i].sprite = healthSprites[i];
                }
            }
            else
            {
                healthImageSlots[i].gameObject.SetActive(false);
            }
        }
    }
}