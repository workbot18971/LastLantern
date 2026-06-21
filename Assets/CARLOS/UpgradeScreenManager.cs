using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UpgradeScreenManager : MonoBehaviour
{
    public static UpgradeScreenManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject upgradePanel;

    [Header("UI Button Texts")]
    [SerializeField] private TextMeshProUGUI option1Text;
    [SerializeField] private TextMeshProUGUI option2Text;
    [SerializeField] private TextMeshProUGUI option3Text;

    private string sceneToLoad;
    private GameObject activePlayer;
    private PlayerInventory activeInventory;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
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

    public void ShowUpgradeScreen(string nextScene, GameObject player)
    {
        sceneToLoad = nextScene;
        activePlayer = player;

        if (TryGetActivePlayerInventory(out activeInventory))
        {
            UpdateUpgradeUI(activeInventory.PlayerClass);
        }

        if (upgradePanel != null)
        {
            upgradePanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    private void UpdateUpgradeUI(PlayerClass playerClass)
    {
        if (option1Text == null || option2Text == null || option3Text == null) return;

        switch (playerClass)
        {
            case PlayerClass.Player1_Fighter:
                option1Text.text = "Extended Torch Light";
                option2Text.text = "Attack Damage (+50%)";
                option3Text.text = "Max Health (+25)";
                break;

            case PlayerClass.Player2_Wizard:
                option1Text.text = "Unlock: Light Spell";
                option2Text.text = "Unlock: Spawn Spell";
                option3Text.text = "Unlock: Invisibility";
                break;

            case PlayerClass.Player3_Rogue:
                option1Text.text = "Unlock: Smoke Bomb";
                option2Text.text = "Movement Speed (+15%)";
                option3Text.text = "Critical Strike (+10%)";
                break;

            case PlayerClass.Player4_Cleric:
                option1Text.text = "Unlock: Healing Touch";
                option2Text.text = "Defense Multiplier (+20%)";
                option3Text.text = "Holy Aura Range (+2m)";
                break;
        }
    }

    public void SelectUpgradeOption1()
    {
        if (activeInventory != null)
        {
            switch (activeInventory.PlayerClass)
            {
                case PlayerClass.Player1_Fighter:
                    activeInventory.HasExtendedTorch = true;
                    Debug.Log("Fighter upgrade: Extended Torch");
                    break;
                case PlayerClass.Player2_Wizard:
                    activeInventory.HasLightCommand = true;
                    Debug.Log("Wizard upgrade: Light Command");
                    break;
                case PlayerClass.Player3_Rogue:
                    activeInventory.HasSmokeBomb = true;
                    Debug.Log("Rogue upgrade: Smoke Bomb");
                    break;
                case PlayerClass.Player4_Cleric:
                    activeInventory.HasHealingTouch = true;
                    Debug.Log("Cleric upgrade: Healing Touch");
                    break;
            }
        }
        FinishUpgrade();
    }

    public void SelectUpgradeOption2()
    {
        if (activeInventory != null)
        {
            switch (activeInventory.PlayerClass)
            {
                case PlayerClass.Player1_Fighter:
                    activeInventory.DamageMultiplier += 0.5f;
                    Debug.Log($"Fighter upgrade: Damage Multiplier is now {activeInventory.DamageMultiplier}");
                    break;
                case PlayerClass.Player2_Wizard:
                    activeInventory.HasSpawnCommand = true;
                    Debug.Log("Wizard upgrade: Spawn Command");
                    break;
                case PlayerClass.Player3_Rogue:
                    activeInventory.MovementSpeedMultiplier += 0.15f;
                    Debug.Log($"Rogue upgrade: Movement Speed Multiplier is now {activeInventory.MovementSpeedMultiplier}");
                    break;
                case PlayerClass.Player4_Cleric:
                    activeInventory.DefenseMultiplier += 0.20f;
                    Debug.Log($"Cleric upgrade: Defense Multiplier is now {activeInventory.DefenseMultiplier}");
                    break;
            }
        }
        FinishUpgrade();
    }

    public void SelectUpgradeOption3()
    {
        if (activeInventory != null)
        {
            switch (activeInventory.PlayerClass)
            {
                case PlayerClass.Player1_Fighter:
                    activeInventory.MaxHealthBonus += 25f;
                    Debug.Log($"Fighter upgrade: Max Health Bonus is now {activeInventory.MaxHealthBonus}");
                    break;
                case PlayerClass.Player2_Wizard:
                    activeInventory.HasInvisCommand = true;
                    Debug.Log("Wizard upgrade: Invisibility Command");
                    break;
                case PlayerClass.Player3_Rogue:
                    activeInventory.CriticalStrikeChance += 0.10f;
                    Debug.Log($"Rogue upgrade: Critical Strike Chance is now {activeInventory.CriticalStrikeChance}");
                    break;
                case PlayerClass.Player4_Cleric:
                    activeInventory.AuraRange += 2.0f;
                    Debug.Log($"Cleric upgrade: Aura Range is now {activeInventory.AuraRange}");
                    break;
            }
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