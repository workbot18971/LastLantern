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
        if (upgradePanel != null) upgradePanel.SetActive(false);
    }

    public void ShowUpgradeScreen(string nextScene)
    {
        sceneToLoad = nextScene;
        upgradePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Connect these to your UI Buttons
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
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneToLoad);
    }
}