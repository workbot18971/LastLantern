using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewMenu : MonoBehaviour
{
    [Header("Panel Management")]
    public GameObject mainMenuPanel;
    public GameObject[] allPanels;

    [Header("Background Management")]
    public GameObject[] allBackgrounds;

    [Header("Audio Settings")]
    public string hoverSFX = "TICK";

    [Header("Debug Settings")]
    public bool showDebugLogs = true;
    private GameObject _lastSelectedObject; // Tracks the currently selected UI element

    void OnEnable()
    {
        if (mainMenuPanel != null)
            OpenPanel(mainMenuPanel);
    }

    void Update()
    {
        // --- DEBUG CHECKER ---
        // Constantly monitors the EventSystem to see if the active selection has changed.
        if (EventSystem.current != null)
        {
            GameObject currentSelected = EventSystem.current.currentSelectedGameObject;

            if (currentSelected != _lastSelectedObject)
            {
                if (showDebugLogs)
                {
                    string oldName = _lastSelectedObject != null ? _lastSelectedObject.name : "Nothing";
                    string newName = currentSelected != null ? currentSelected.name : "Nothing";
                    Debug.Log($"[Menu Debug] Selection jumped from '{oldName}' ---> '{newName}'");
                }

                _lastSelectedObject = currentSelected;
            }
        }
    }

    // --- PANEL NAVIGATION ---

    public void OpenPanel(GameObject targetPanel)
    {
        Debug.Log($"OpenPanel called. Target: {(targetPanel != null ? targetPanel.name : "NULL")}. allPanels count: {allPanels.Length}");
        
        foreach (GameObject panel in allPanels)
        {
            bool shouldBeActive = panel == targetPanel;
            Debug.Log($"  Panel: {panel.name} → SetActive({shouldBeActive})");
            if (panel != null)
                panel.SetActive(shouldBeActive);
        }

        // 2. Automatically find the first button/slider in the new panel and select it
        if (targetPanel != null)
        {
            Selectable firstSelectable = targetPanel.GetComponentInChildren<Selectable>();

            if (firstSelectable != null)
            {
                if (showDebugLogs)
                    Debug.Log($"[Menu Debug] Opened Panel: {targetPanel.name}. Auto-selecting: {firstSelectable.gameObject.name}");

                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectable.gameObject);
            }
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

    public void OnButtonHighlighted(GameObject backgroundToActivate)
    {
        // 1. Play Sound
        if (AudioManager.instance != null && !string.IsNullOrEmpty(hoverSFX))
        {
            AudioManager.instance.PlaySFX(hoverSFX);
        }

        // 2. Change Background
        SetBackground(backgroundToActivate);
    }

    // NEW FIX: Call this when the mouse enters a button to sync the EventSystem
    public void SyncMouseSelection(GameObject hoveredButton)
    {
        if (EventSystem.current != null && hoveredButton != null)
        {
            // Only update if it's not already selected to avoid spamming the EventSystem
            if (EventSystem.current.currentSelectedGameObject != hoveredButton)
            {
                if (showDebugLogs)
                    Debug.Log($"[Menu Debug] Mouse hover detected. Forcing EventSystem to select: {hoveredButton.name}");

                EventSystem.current.SetSelectedGameObject(hoveredButton);
            }
        }
    }

    public void LoadNetworkScene(string sceneName)
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.SceneManager.LoadScene(sceneName,
                UnityEngine.SceneManagement.LoadSceneMode.Single);
        }
        else
        {
            Debug.LogWarning("[Menu] LoadNetworkScene called but we are not the server.");
        }
    }

    // --- SCENE MANAGEMENT ---

    public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

    public void QuitGame() => Application.Quit();
}