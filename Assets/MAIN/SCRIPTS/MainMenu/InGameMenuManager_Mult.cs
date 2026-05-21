using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class InGameMenuManager_Mult : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject inGameMenuPanel;

    [Header("Input Action Names")]
    [SerializeField] private string playerEscapeAction = "Escape";
    [SerializeField] private string uiEscapeAction = "Escape";

    private PlayerInput playerInput;
    private bool isMenuOpen = false;

    void Start()
    {
        if (inGameMenuPanel != null)
            inGameMenuPanel.SetActive(false);

        // Find the local player's PlayerInput after they spawn
        StartCoroutine(FindLocalPlayerInput());
    }

    private System.Collections.IEnumerator FindLocalPlayerInput()
    {
        // Wait until the local player is spawned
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

        playerInput = found;
        SubscribeToInput();
    }

    private void SubscribeToInput()
    {
        if (playerInput == null) return;
        playerInput.actions.FindActionMap("Player").FindAction(playerEscapeAction).performed += OnEscapePressed;
        playerInput.actions.FindActionMap("UI").FindAction(uiEscapeAction).performed += OnEscapePressed;
    }

    private void OnDisable()
    {
        if (playerInput != null)
        {
            playerInput.actions.FindActionMap("Player").FindAction(playerEscapeAction).performed -= OnEscapePressed;
            playerInput.actions.FindActionMap("UI").FindAction(uiEscapeAction).performed -= OnEscapePressed;
        }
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
            playerInput.SwitchCurrentActionMap("UI");

        // Show and unlock cursor so player can click buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isMenuOpen = false;
        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(false);
        if (playerInput != null)
            playerInput.SwitchCurrentActionMap("Player");

        // Hide cursor again when back in game
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void LoadMainMenu(string sceneName)
    {
        // Only the server can load scenes through NGO
        if (NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
        else
        {
            // Client disconnects and loads menu locally
            NetworkManager.Singleton.Shutdown();
            SceneManager.LoadScene(sceneName);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}