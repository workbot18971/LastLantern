using UnityEngine;
using UnityEngine.SceneManagement;

public class UpgradeScreenManager : MonoBehaviour
{
    public static UpgradeScreenManager Instance;

    [Header("UI References")]
    public GameObject upgradePanel;

    private string sceneToLoad;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Un-comment this temporarily if you need to wipe your saves while testing!
        // PlayerPrefs.DeleteAll();

        if (upgradePanel != null) upgradePanel.SetActive(false);
    }

    public void ShowUpgradeScreen(string nextScene)
    {
        sceneToLoad = nextScene;
        upgradePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Connect these to your UI Buttons
    public void SelectUpgradeOption1() { ApplyUpgrade("HasLightCommand"); }
    public void SelectUpgradeOption2() { ApplyUpgrade("HasSpawnCommand"); }
    public void SelectUpgradeOption3() { ApplyUpgrade("HasHealthUpgrade"); } // Example

    private void ApplyUpgrade(string playerPrefsKey)
    {
        Debug.Log("Upgrade Unlocked: " + playerPrefsKey);

        // Save the specific upgrade to Unity's memory (1 = Unlocked)
        PlayerPrefs.SetInt(playerPrefsKey, 1);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneToLoad);
    }
}