using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class UpgradeScreenManager : MonoBehaviour
{
    public static UpgradeScreenManager Instance { get; private set; }

    [System.Serializable]
    private class UpgradeDefinition
    {
        public string displayName;
        public PlayerClass restrictedClass;
        // Determines if the upgrade can be offered (e.g. returns false if a one-time spell is already unlocked)
        public System.Func<PlayerInventory, bool> isEligible;
        // Logic to apply the upgrade
        public System.Action<PlayerInventory> applyUpgrade;

        public UpgradeDefinition(string name, PlayerClass pClass, System.Func<PlayerInventory, bool> eligibilityCheck, System.Action<PlayerInventory> applicationEffect)
        {
            displayName = name;
            restrictedClass = pClass;
            isEligible = eligibilityCheck;
            applyUpgrade = applicationEffect;
        }
    }

    [Header("UI References")]
    [SerializeField] private GameObject upgradePanel;

    [Header("UI Button Texts")]
    [SerializeField] private TextMeshProUGUI option1Text;
    [SerializeField] private TextMeshProUGUI option2Text;
    [SerializeField] private TextMeshProUGUI option3Text;

    private string sceneToLoad;
    private GameObject activePlayer;
    private PlayerInventory activeInventory;

    // Stores all upgrades available in the game
    private List<UpgradeDefinition> masterUpgradePool;
    // Stores the active 3 options displayed on the current screen
    private List<UpgradeDefinition> currentlyDisplayedOptions = new List<UpgradeDefinition>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            InitializeMasterUpgradePool();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
    }

    private void InitializeMasterUpgradePool()
    {
        masterUpgradePool = new List<UpgradeDefinition>
        {
            // --- FIGHTER UPGRADES ---
            new UpgradeDefinition("Extended Torch Light", PlayerClass.Player1_Fighter,
                inv => !inv.HasExtendedTorch,
                inv => inv.HasExtendedTorch = true),

            new UpgradeDefinition("Attack Damage (+50%)", PlayerClass.Player1_Fighter,
                inv => true, // Infinite upgrade
                inv => inv.DamageMultiplier += 0.5f),

            new UpgradeDefinition("Max Health (+25)", PlayerClass.Player1_Fighter,
                inv => true,
                inv => inv.MaxHealthBonus += 25f),

            // --- WIZARD UPGRADES ---
            new UpgradeDefinition("Unlock: Light Spell", PlayerClass.Player2_Wizard,
                inv => !inv.HasLightCommand,
                inv => inv.HasLightCommand = true),

            new UpgradeDefinition("Unlock: Spawn Spell", PlayerClass.Player2_Wizard,
                inv => !inv.HasSpawnCommand,
                inv => inv.HasSpawnCommand = true),

            new UpgradeDefinition("Unlock: Invisibility", PlayerClass.Player2_Wizard,
                inv => !inv.HasInvisCommand,
                inv => inv.HasInvisCommand = true),

            new UpgradeDefinition("Unlock: Shrink Spell", PlayerClass.Player2_Wizard,
                inv => !inv.HasShrinkCommand,
                inv => inv.HasShrinkCommand = true), // New Shrink spell upgrade

            // --- ROGUE UPGRADES ---
            new UpgradeDefinition("Unlock: Smoke Bomb", PlayerClass.Player3_Rogue,
                inv => !inv.HasSmokeBomb,
                inv => inv.HasSmokeBomb = true),

            new UpgradeDefinition("Movement Speed (+15%)", PlayerClass.Player3_Rogue,
                inv => true,
                inv => inv.MovementSpeedMultiplier += 0.15f),

            new UpgradeDefinition("Critical Strike (+10%)", PlayerClass.Player3_Rogue,
                inv => true,
                inv => inv.CriticalStrikeChance += 0.10f),

            // --- CLERIC UPGRADES ---
            new UpgradeDefinition("Unlock: Healing Touch", PlayerClass.Player4_Cleric,
                inv => !inv.HasHealingTouch,
                inv => inv.HasHealingTouch = true),

            new UpgradeDefinition("Defense Multiplier (+20%)", PlayerClass.Player4_Cleric,
                inv => true,
                inv => inv.DefenseMultiplier += 0.20f),

            new UpgradeDefinition("Holy Aura Range (+2m)", PlayerClass.Player4_Cleric,
                inv => true,
                inv => inv.AuraRange += 2.0f)
        };
    }

    public void ShowUpgradeScreen(string nextScene, GameObject player)
    {
        sceneToLoad = nextScene;
        activePlayer = player;

        if (TryGetActivePlayerInventory(out activeInventory))
        {
            GenerateRandomUpgrades(activeInventory);
        }

        if (upgradePanel != null)
        {
            upgradePanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    private void GenerateRandomUpgrades(PlayerInventory inventory)
    {
        // 1. Find all upgrades matching this player class that aren't unlocked yet
        List<UpgradeDefinition> eligibleUpgrades = new List<UpgradeDefinition>();
        foreach (var upgrade in masterUpgradePool)
        {
            if (upgrade.restrictedClass == inventory.PlayerClass && upgrade.isEligible(inventory))
            {
                eligibleUpgrades.Add(upgrade);
            }
        }

        // 2. Shuffle the eligible list
        ShuffleList(eligibleUpgrades);

        // 3. Take up to 3 random upgrades
        currentlyDisplayedOptions.Clear();
        int countToTake = Mathf.Min(3, eligibleUpgrades.Count);
        for (int i = 0; i < countToTake; i++)
        {
            currentlyDisplayedOptions.Add(eligibleUpgrades[i]);
        }

        // 4. Update UI Text components
        UpdateUIElements();
    }

    private void UpdateUIElements()
    {
        // Hide option texts initially in case there are fewer than 3 options left
        option1Text.text = "---";
        option2Text.text = "---";
        option3Text.text = "---";

        if (currentlyDisplayedOptions.Count > 0 && option1Text != null)
            option1Text.text = currentlyDisplayedOptions[0].displayName;

        if (currentlyDisplayedOptions.Count > 1 && option2Text != null)
            option2Text.text = currentlyDisplayedOptions[1].displayName;

        if (currentlyDisplayedOptions.Count > 2 && option3Text != null)
            option3Text.text = currentlyDisplayedOptions[2].displayName;
    }

    // Helper method to shuffle lists using Fisher-Yates algorithm
    private void ShuffleList<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    public void SelectUpgradeOption1()
    {
        ApplyOption(0);
    }

    public void SelectUpgradeOption2()
    {
        ApplyOption(1);
    }

    public void SelectUpgradeOption3()
    {
        ApplyOption(2);
    }

    private void ApplyOption(int index)
    {
        if (activeInventory != null && index < currentlyDisplayedOptions.Count)
        {
            UpgradeDefinition selectedUpgrade = currentlyDisplayedOptions[index];
            selectedUpgrade.applyUpgrade(activeInventory);
            Debug.Log($"Applied Roguelike Upgrade: {selectedUpgrade.displayName}");
        }
        FinishUpgrade();
    }

    private bool TryGetActivePlayerInventory(out PlayerInventory inventory)
    {
        inventory = null;
        if (activePlayer != null)
        {
            return activePlayer.TryGetComponent<PlayerInventory>(out inventory);
        }
        Debug.LogError("[Upgrade] Active player reference is missing.");
        return false;
    }

    private void FinishUpgrade()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneToLoad);
    }
}