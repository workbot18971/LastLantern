using UnityEngine;
using UnityEngine.SceneManagement;

public class UpgradeScreenManager : MonoBehaviour
{
    public static UpgradeScreenManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject upgradePanel;

    private string sceneToLoad;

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

    public void ShowUpgradeScreen(string nextScene)
    {
        sceneToLoad = nextScene;

        if (upgradePanel != null)
        {
            upgradePanel.SetActive(true);
        }

        // Pause game time while selecting upgrades
        Time.timeScale = 0f;
    }

    // Connect these to your UI Buttons in the inspector
    public void SelectUpgradeOption1()
    {
        SpellData.HasLightCommand = true;
        FinishUpgrade();
    }

    public void SelectUpgradeOption2()
    {
        SpellData.HasSpawnCommand = true;
        FinishUpgrade();
    }

    public void SelectUpgradeOption3()
    {
        SpellData.HasInvisCommand = true;
        FinishUpgrade();
    }

    private void FinishUpgrade()
    {
        // Restore normal time before loading the next scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneToLoad);
    }
}