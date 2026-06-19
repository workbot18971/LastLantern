using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InGameMenuManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject inGameMenuPanel;

    [Header("Player Detection")]
    [Tooltip("Tag used to find the active player. Must match the tag on your player prefabs.")]
    [SerializeField] private string playerTag = "Player";

    private PlayerInputBroker currentPlayerBroker;
    private PlayerInput currentPlayerInput;
    private bool isMenuOpen = false;

    // Tracks the frame index of the last toggle to prevent double-triggering in a single frame
    private int lastToggleFrame = -1;

    // -----------------------------------------------------------------------
    //  UNITY LIFECYCLE
    // -----------------------------------------------------------------------

    private void Start()
    {
        if (inGameMenuPanel != null)
            inGameMenuPanel.SetActive(false);

        RefreshPlayerReference();
    }

    private void Update()
    {
        if (currentPlayerBroker == null)
            RefreshPlayerReference();
    }

    private void OnDisable()
    {
        Unsubscribe(currentPlayerBroker);
    }

    // -----------------------------------------------------------------------
    //  PLAYER REFERENCE
    // -----------------------------------------------------------------------

    public void RefreshPlayerReference()
    {
        Unsubscribe(currentPlayerBroker);
        currentPlayerBroker = null;
        currentPlayerInput = null;

        GameObject playerObject = GameObject.FindWithTag(playerTag);
        if (playerObject == null) return;

        currentPlayerBroker = playerObject.GetComponent<PlayerInputBroker>();
        currentPlayerInput = playerObject.GetComponent<PlayerInput>();

        if (currentPlayerBroker != null)
        {
            Subscribe(currentPlayerBroker);
            currentPlayerInput?.SwitchCurrentActionMap(isMenuOpen ? "UI" : "Player");
        }
    }

    // -----------------------------------------------------------------------
    //  INPUT SUBSCRIPTION
    // -----------------------------------------------------------------------

    private void Subscribe(PlayerInputBroker broker)
    {
        if (broker != null) broker.OnEscapePressed += ToggleMenu;
    }

    private void Unsubscribe(PlayerInputBroker broker)
    {
        if (broker != null) broker.OnEscapePressed -= ToggleMenu;
    }

    // -----------------------------------------------------------------------
    //  MENU CONTROL
    // -----------------------------------------------------------------------

    public void ToggleMenu()
    {
        // If we already toggled the menu this frame, ignore this call
        if (Time.frameCount == lastToggleFrame) return;
        lastToggleFrame = Time.frameCount;

        if (isMenuOpen) ResumeGame();
        else OpenMenu();
    }

    public void OpenMenu()
    {
        isMenuOpen = true;
        inGameMenuPanel?.SetActive(true);
        currentPlayerInput?.SwitchCurrentActionMap("UI");
    }

    public void ResumeGame()
    {
        isMenuOpen = false;
        inGameMenuPanel?.SetActive(false);
        currentPlayerInput?.SwitchCurrentActionMap("Player");
    }

    // -----------------------------------------------------------------------
    //  SCENE MANAGEMENT
    // -----------------------------------------------------------------------

    public void LoadMainMenu(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}