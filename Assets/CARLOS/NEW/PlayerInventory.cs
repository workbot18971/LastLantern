using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Unlocked Spells / Commands")]
    [SerializeField] private bool hasLightCommand = false;
    [SerializeField] private bool hasSpawnCommand = false;
    [SerializeField] private bool hasInvisCommand = false;

    // Public properties to read the values elsewhere
    public bool HasLightCommand
    {
        get => hasLightCommand;
        set => hasLightCommand = value;
    }

    public bool HasSpawnCommand
    {
        get => hasSpawnCommand;
        set => hasSpawnCommand = value;
    }

    public bool HasInvisCommand
    {
        get => hasInvisCommand;
        set => hasInvisCommand = value;
    }

    [Header("Persistence")]
    [Tooltip("If checked, this player object will survive when loading new scenes.")]
    [SerializeField] private bool persistAcrossScenes = true;

    private void Awake()
    {
        if (persistAcrossScenes)
        {
            // Ensure this player and its inventory survive scene loads
            DontDestroyOnLoad(transform.root.gameObject);
        }
    }

    public void ResetAllSpells()
    {
        hasLightCommand = false;
        hasSpawnCommand = false;
        hasInvisCommand = false;
    }
}