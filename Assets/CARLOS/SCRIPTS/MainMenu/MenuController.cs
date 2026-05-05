using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MenuController : MonoBehaviour
{
    [Header("Panel Management")]
    public GameObject defaultPanel;
    public GameObject[] localPanels;

    [Header("UI References")]
    public GameObject hoverIcon;
    public GameObject[] buttons;
    public Transform[] iconPositions;

    [Header("Audio Settings")]
    public string hoverSFX = "TICK";

    private GameObject lastSelected;
    private bool isInitialized = false;

    // --- INITIALIZATION ---

    void Start()
    {
        // Music logic removed - handled by SceneAudioManager now
        Invoke("EnableAudio", 0.1f);
    }

    void OnEnable()
    {
        if (defaultPanel != null)
            OpenSpecificPanel(defaultPanel);

        if (buttons.Length > 0)
        {
            StartCoroutine(SetInitialSelection());
        }
    }

    System.Collections.IEnumerator SetInitialSelection()
    {
        yield return null;
        if (buttons.Length > 0 && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(buttons[0]);
            UpdateIconPosition(buttons[0]);
            lastSelected = buttons[0];
        }
    }

    // --- PANEL MANAGEMENT ---

    public void OpenSpecificPanel(GameObject targetPanel)
    {
        foreach (GameObject panel in localPanels)
        {
            if (panel != null)
                panel.SetActive(panel == targetPanel);
        }
    }

    // --- SELECTION LOGIC ---

    void Update()
    {
        if (EventSystem.current == null) return;

        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;

        if (currentSelected == null && lastSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(lastSelected);
            return;
        }

        if (currentSelected != null && currentSelected != lastSelected)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                if (currentSelected == buttons[i])
                {
                    UpdateIconPosition(currentSelected);
                    lastSelected = currentSelected;
                    break;
                }
            }
        }
    }

    private void UpdateIconPosition(GameObject selectedObject)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (selectedObject == buttons[i])
            {
                if (hoverIcon != null)
                {
                    hoverIcon.SetActive(true);
                    hoverIcon.transform.position = iconPositions[i].position;
                }

                // Play SFX only (TICK)
                if (isInitialized && AudioManager.instance != null && !string.IsNullOrEmpty(hoverSFX))
                {
                    AudioManager.instance.PlaySFX(hoverSFX);
                }
                break;
            }
        }
    }

    // --- HELPERS ---

    void EnableAudio() => isInitialized = true;

    public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

    public void QuitGame() => Application.Quit();

    public void OnHoverEnter(int index)
    {
        if (index >= 0 && index < buttons.Length)
            EventSystem.current.SetSelectedGameObject(buttons[index]);
    }
}