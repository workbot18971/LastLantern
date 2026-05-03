using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    // Add all your panels to this array in the Inspector
    public GameObject[] allPanels;

    [Header("UI References")]
    public GameObject hoverIcon;
    public Transform[] iconPositions;
    public GameObject[] buttons;

    [Header("Audio Settings")]
    public string menuMusicName = "MenuTheme";

    private GameObject lastSelected;
    private bool isInitialized = false;

    void Start()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlayMusic(menuMusicName);

        // Ensure we start on the Main Menu panel
        OpenSpecificPanel(mainMenuPanel);

        if (buttons.Length > 0)
        {
            EventSystem.current.SetSelectedGameObject(buttons[0]);
            UpdateIconPosition(buttons[0]);
            lastSelected = buttons[0];
        }

        Invoke("EnableAudio", 0.1f);
    }

    // --- PANEL MANAGEMENT SYSTEM ---

    /// <summary>
    /// This is the "Master Switch." Call this and pass in the panel you want to see.
    /// </summary>
    public void OpenSpecificPanel(GameObject targetPanel)
    {
        foreach (GameObject panel in allPanels)
        {
            if (panel != null)
            {
                // If the panel is the target, set active. Otherwise, set inactive.
                panel.SetActive(panel == targetPanel);
            }
        }
    }

    // --- BUTTON FUNCTIONS ---

    public void OpenSettings() => OpenSpecificPanel(allPanels[1]); // Example index
    // Or drag the panel directly into the Inspector event (recommended)

    public void BackToMain() => OpenSpecificPanel(mainMenuPanel);

    public void PlayGame() => SceneManager.LoadScene("LoadingScreen");

    public void QuitGame() => Application.Quit();

    public void OpenCredits() => SceneManager.LoadScene("MultScene");


    // --- SELECTION & HOVER LOGIC (Your Original Logic) ---

    void EnableAudio() => isInitialized = true;

    void Update()
    {
        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;

        if (currentSelected == null && lastSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(lastSelected);
            return;
        }

        if (currentSelected != null && currentSelected != lastSelected)
        {
            UpdateIconPosition(currentSelected);
            lastSelected = currentSelected;
        }
    }

    private void UpdateIconPosition(GameObject selectedObject)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (selectedObject == buttons[i])
            {
                hoverIcon.SetActive(true);
                hoverIcon.transform.position = iconPositions[i].position;

                if (isInitialized && AudioManager.instance != null)
                {
                    AudioManager.instance.PlaySFX("TICK");
                }
                break;
            }
        }
    }

    public void OnHoverEnter(int index)
    {
        EventSystem.current.SetSelectedGameObject(buttons[index]);
    }
}