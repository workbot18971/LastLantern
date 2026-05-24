using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMenu : MonoBehaviour
{
    [Header("Panel Management")]
    public GameObject mainMenuPanel; // Assign your Main Menu GameObject here
    public GameObject[] allPanels;   // Drag all your menu panels here

    [Header("Background Management")]
    public GameObject[] allBackgrounds; // Drag all background images/objects here

    [Header("Audio Settings")]
    public string hoverSFX = "TICK";

    void OnEnable()
    {
        // Start by opening the main menu
        if (mainMenuPanel != null)
            OpenPanel(mainMenuPanel);
    }

    // --- PANEL NAVIGATION ---

    public void OpenPanel(GameObject targetPanel)
    {
        foreach (GameObject panel in allPanels)
        {
            if (panel != null)
                panel.SetActive(panel == targetPanel);
        }
    }

    public void GoToMainMenu()
    {
        OpenPanel(mainMenuPanel);
    }

    // --- BACKGROUND MANAGEMENT ---

    public void SetBackground(GameObject targetBackground)
    {
        foreach (GameObject bg in allBackgrounds)
        {
            if (bg != null)
                bg.SetActive(bg == targetBackground);
        }
    }

    // --- EVENTS & HELPERS ---

    // Use this for the Event Trigger: Pointer Enter
    public void OnButtonHover(GameObject backgroundToActivate)
    {
        // 1. Play Sound
        if (AudioManager.instance != null && !string.IsNullOrEmpty(hoverSFX))
        {
            AudioManager.instance.PlaySFX(hoverSFX);
        }

        // 2. Change Background
        SetBackground(backgroundToActivate);
    }

    // --- SCENE MANAGEMENT ---

    public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

    public void QuitGame() => Application.Quit();
}