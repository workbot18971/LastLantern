using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    [Header("UI References")]
    public GameObject hoverIcon;
    public Transform[] iconPositions;
    public GameObject[] buttons;

    [Header("Audio Settings")]
    public string menuMusicName = "MenuTheme";

    private GameObject lastSelected;
    private bool isInitialized = false; // The Safety Switch

    void Start()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.PlayMusic(menuMusicName);

        if (buttons.Length > 0)
        {
            EventSystem.current.SetSelectedGameObject(buttons[0]);
            UpdateIconPosition(buttons[0]);
            lastSelected = buttons[0];
        }

        // We use a small trick to wait until the end of the frame
        // so the first 'Select' doesn't make noise.
        Invoke("EnableAudio", 0.1f);
    }

    void EnableAudio()
    {
        isInitialized = true;
    }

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

                // ONLY play the sound if initialization is finished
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

    public void PlayGame() => SceneManager.LoadScene("LoadingScreen");
    

    // Call this function when the Settings button is clicked
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    // Call this function when the Back/Close button is clicked
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
    public void QuitGame() => Application.Quit();
}