using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The tag assigned to your player GameObject.")]
    [SerializeField] private string playerTag = "Player";

    [Header("UI Containers")]
    [Tooltip("The parent GameObject containing all health slots. Used to hide the UI during spectator mode.")]
    [SerializeField] private GameObject healthPanelContainer;

    [Header("UI Settings (Damage Stacks)")]
    [Tooltip("Drag the 4 Image components from your Canvas Hierarchy here.")]
    [SerializeField] private Image[] healthImageSlots = new Image[4];

    [Tooltip("Drag the 4 Sprites from your Project folder here (index 0 is 75 HP, index 3 is 0 HP).")]
    [SerializeField] private Sprite[] healthSprites = new Sprite[4];

    // Hidden private references assigned dynamically at runtime
    private PlayerHealth playerHealth;
    private PlayerDeathHandler deathHandler;

    private void Awake()
    {
        FindPlayerDependencies();
    }

    private void OnEnable()
    {
        // Find dependencies on enable to ensure robust tracking if the player respawns or transition scenes
        FindPlayerDependencies();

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

    /// <summary>
    /// Finds the GameObject using your custom tag and extracts the required health and death components.
    /// </summary>
    private void FindPlayerDependencies()
    {
        if (playerHealth == null || deathHandler == null)
        {
            GameObject player = GameObject.FindWithTag(playerTag);
            if (player != null)
            {
                if (playerHealth == null)
                {
                    playerHealth = player.GetComponent<PlayerHealth>();
                }
                if (deathHandler == null)
                {
                    deathHandler = player.GetComponent<PlayerDeathHandler>();
                }
            }
        }
    }

    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        UpdateHealthUI(currentHealth, maxHealth);
    }

    private void HideHealthUI()
    {
        if (healthPanelContainer != null)
        {
            healthPanelContainer.SetActive(false);
        }
    }

    private void HandleRespawn()
    {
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