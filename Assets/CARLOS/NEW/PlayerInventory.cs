using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private PlayerClass playerClass = PlayerClass.Player1_Fighter;
    public PlayerClass PlayerClass => playerClass;

    [Header("Player 1: Fighter Upgrades")]
    [SerializeField] private bool hasExtendedTorch = false;
    [SerializeField] private float damageMultiplier = 1.0f;
    [SerializeField] private float maxHealthBonus = 0.0f;

    public bool HasExtendedTorch { get => hasExtendedTorch; set => hasExtendedTorch = value; }
    public float DamageMultiplier { get => damageMultiplier; set => damageMultiplier = value; }
    public float MaxHealthBonus { get => maxHealthBonus; set => maxHealthBonus = value; }

    [Header("Player 2: Wizard Upgrades")]
    [SerializeField] private bool hasLightCommand = false;
    [SerializeField] private bool hasSpawnCommand = false;
    [SerializeField] private bool hasInvisCommand = false;
    [SerializeField] private bool hasShrinkCommand = false; // Added private field

    public bool HasLightCommand { get => hasLightCommand; set => hasLightCommand = value; }
    public bool HasSpawnCommand { get => hasSpawnCommand; set => hasSpawnCommand = value; }
    public bool HasInvisCommand { get => hasInvisCommand; set => hasInvisCommand = value; }
    public bool HasShrinkCommand { get => hasShrinkCommand; set => hasShrinkCommand = value; } // Added public property

    [Header("Player 3: Rogue Upgrades")]
    [SerializeField] private bool hasSmokeBomb = false;
    [SerializeField] private float movementSpeedMultiplier = 1.0f;
    [SerializeField] private float criticalStrikeChance = 0.05f;

    public bool HasSmokeBomb { get => hasSmokeBomb; set => hasSmokeBomb = value; }
    public float MovementSpeedMultiplier { get => movementSpeedMultiplier; set => movementSpeedMultiplier = value; }
    public float CriticalStrikeChance { get => criticalStrikeChance; set => criticalStrikeChance = value; }

    [Header("Player 4: Cleric Upgrades")]
    [SerializeField] private bool hasHealingTouch = false;
    [SerializeField] private float defenseMultiplier = 1.0f;
    [SerializeField] private float auraRange = 2.0f;

    public bool HasHealingTouch { get => hasHealingTouch; set => hasHealingTouch = value; }
    public float DefenseMultiplier { get => defenseMultiplier; set => defenseMultiplier = value; }
    public float AuraRange { get => auraRange; set => auraRange = value; }

    [Header("Persistence")]
    [Tooltip("If checked, this player object will survive when loading new scenes.")]
    [SerializeField] private bool persistAcrossScenes = true;

    private void Awake()
    {
        if (persistAcrossScenes)
        {
            DontDestroyOnLoad(transform.root.gameObject);
        }
    }

    public void ResetAllUpgrades()
    {
        // Fighter
        hasExtendedTorch = false;
        damageMultiplier = 1.0f;
        maxHealthBonus = 0.0f;

        // Wizard
        hasLightCommand = false;
        hasSpawnCommand = false;
        hasInvisCommand = false;
        hasShrinkCommand = false; // Added reset

        // Rogue
        hasSmokeBomb = false;
        movementSpeedMultiplier = 1.0f;
        criticalStrikeChance = 0.05f;

        // Cleric
        hasHealingTouch = false;
        defenseMultiplier = 1.0f;
        auraRange = 2.0f;
    }
}