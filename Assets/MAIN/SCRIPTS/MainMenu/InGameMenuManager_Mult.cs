using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class InGameMenuManager_Multi : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject inGameMenuPanel;

    [Header("Input Action Names")]
    [SerializeField] private string playerEscapeAction = "Escape";

    private PlayerInput playerInput;
    private bool isMenuOpen = false;

    private void OnEnable()
    {
        StartCoroutine(FindLocalPlayerInput());
        NetworkManager.Singleton.OnClientDisconnectCallback += OnDisconnected;
    }

    private void OnDisable()
    {
        if (playerInput != null)
        {
            playerInput.actions.FindActionMap("Player").FindAction(playerEscapeAction).performed -= OnEscapePressed;
            playerInput.actions.FindActionMap("UI").FindAction("Escape").performed -= OnEscapePressed;
        }
        playerInput = null;

        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnDisconnected;
    }

    private System.Collections.IEnumerator FindLocalPlayerInput()
    {
        PlayerInput found = null;

        while (found == null)
        {
            foreach (var pc in FindObjectsByType<PlayerController>(FindObjectsInactive.Exclude))
            {
                if (pc.IsOwner)
                {
                    found = pc.GetComponent<PlayerInput>();
                    break;
                }
            }
            yield return null;
        }

        yield return null;
        yield return null;

        playerInput = found;

        // Force back to Player map regardless of previous state
        playerInput.SwitchCurrentActionMap("Player");

        SubscribeToInput();
    }

    private void SubscribeToInput()
    {
        if (playerInput == null) return;

        // Unsubscribe from both first to avoid duplicates
        playerInput.actions.FindActionMap("Player").FindAction(playerEscapeAction).performed -= OnEscapePressed;
        playerInput.actions.FindActionMap("UI").FindAction("Escape").performed -= OnEscapePressed;

        // Then subscribe only to Player map
        playerInput.actions.FindActionMap("Player").FindAction(playerEscapeAction).performed += OnEscapePressed;
    }

    private void OnEscapePressed(InputAction.CallbackContext context)
    {
        ToggleMenu();
    }

    public void ToggleMenu()
    {
        if (isMenuOpen) ResumeGame();
        else OpenMenu();
    }

    public void OpenMenu()
    {
        isMenuOpen = true;
        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(true);
        if (playerInput != null)
        {
            playerInput.SwitchCurrentActionMap("UI");
            // Listen for Escape in UI map to close the menu
            playerInput.actions.FindActionMap("UI").FindAction("Escape").performed += OnEscapePressed;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isMenuOpen = false;
        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(false);
        if (playerInput != null)
        {
            // Unsubscribe from UI Escape before switching back
            playerInput.actions.FindActionMap("UI").FindAction("Escape").performed -= OnEscapePressed;
            playerInput.SwitchCurrentActionMap("Player");
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void LoadMainMenu(string sceneName)
    {
        if (playerInput != null)
            playerInput.SwitchCurrentActionMap("Player");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsClient)
            NetworkManager.Singleton.Shutdown();

        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void OnDisconnected(ulong clientId)
    {
        if (clientId != NetworkManager.Singleton.LocalClientId) return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        NetworkManager.Singleton.Shutdown();
        SceneManager.LoadScene("MainMenu");
    }
}