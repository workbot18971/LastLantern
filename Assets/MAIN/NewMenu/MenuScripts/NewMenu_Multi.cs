using Unity.Netcode;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewMenu_Multi : MonoBehaviour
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

    private GameObject _lastSelectedObject;

    void OnEnable()
    {
        if (mainMenuPanel != null)
            OpenPanel(mainMenuPanel);
    }

    void Update()
    {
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
        Debug.Log($"OpenPanel called for {(targetPanel != null ? targetPanel.name : "NULL")}\n{System.Environment.StackTrace}");

        foreach (GameObject panel in allPanels)
        {
            bool shouldBeActive = panel == targetPanel;
            if (panel != null)
                panel.SetActive(shouldBeActive);
        }

        if (targetPanel != null)
        {
            Selectable firstSelectable = targetPanel.GetComponentInChildren<Selectable>();
            if (firstSelectable != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectable.gameObject);
            }
        }
    }

    public void GoToMainMenu()
    {
        // If we are connected, shut down NGO first
        if (NetworkManager.Singleton != null &&
            (NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsClient))
        {
            NetworkManager.Singleton.Shutdown();
        }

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
        if (AudioManager.instance != null && !string.IsNullOrEmpty(hoverSFX))
            AudioManager.instance.PlaySFX(hoverSFX);

        SetBackground(backgroundToActivate);
    }

    public void SyncMouseSelection(GameObject hoveredButton)
    {
        if (EventSystem.current != null && hoveredButton != null)
        {
            if (EventSystem.current.currentSelectedGameObject != hoveredButton)
                EventSystem.current.SetSelectedGameObject(hoveredButton);
        }
    }

    // --- MULTIPLAYER ---

    // Call this from the Host button's OnClick
    public async void OnHostPressed(GameObject hostPanel)
    {
        OpenPanel(hostPanel);

        await RelayManager.Instance.InitializeUGS();

        // LobbyUI on the host panel handles the rest
    }

    // Call this from the Client Join button's OnClick
    public void OnClientJoinSuccess(GameObject hostPanel)
    {
        if (hostPanel != null)
        {
            // Hide all sibling panels first
            Transform parent = hostPanel.transform.parent;
            foreach (Transform child in parent)
                child.gameObject.SetActive(false);

            hostPanel.SetActive(true);

            LobbyUI lobbyUI = hostPanel.GetComponent<LobbyUI>();
            if (lobbyUI != null)
                lobbyUI.SetupClientView();
        }
    }

    // --- SCENE MANAGEMENT ---

    public void LoadNetworkScene(string sceneName)
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.SceneManager.LoadScene(sceneName,
                LoadSceneMode.Single);
        }
        else
        {
            Debug.LogWarning("[Menu] LoadNetworkScene called but we are not the server.");
        }
    }

    public void LoadScene(string sceneName) => SceneManager.LoadScene(sceneName);

    public void QuitGame() => Application.Quit();
}