using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InGameMenuManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject inGameMenuPanel;

    [Header("Player Target")]
    [Tooltip("Drop your Player GameObject here.")]
    [SerializeField] private GameObject playerTarget;

    [Header("Input Action Names")]
    [Tooltip("The exact name of the pause action in your Player action map")]
    [SerializeField] private string playerEscapeAction = "Escape";
    [Tooltip("The exact name of the pause action in your UI action map")]
    [SerializeField] private string uiEscapeAction = "Escape";

    private PlayerInput playerInput;
    private bool isMenuOpen = false;

    private void Awake()
    {
        if (playerTarget != null)
        {
            playerInput = playerTarget.GetComponent<PlayerInput>();
        }
    }

    private void OnEnable()
    {
        // Subscribe to the input actions via code so we don't break movement!
        if (playerInput != null)
        {
            playerInput.actions.FindActionMap("Player").FindAction(playerEscapeAction).performed += OnEscapePressed;
            playerInput.actions.FindActionMap("UI").FindAction(uiEscapeAction).performed += OnEscapePressed;
        }
    }

    private void OnDisable()
    {
        // Always unsubscribe when the script is disabled to prevent memory errors
        if (playerInput != null)
        {
            playerInput.actions.FindActionMap("Player").FindAction(playerEscapeAction).performed -= OnEscapePressed;
            playerInput.actions.FindActionMap("UI").FindAction(uiEscapeAction).performed -= OnEscapePressed;
        }
    }

    void Start()
    {
        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(false);
    }

    // The Input System calls this automatically when the button is pressed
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

        // Switch to UI controls
        if (playerInput != null)
        {
            playerInput.SwitchCurrentActionMap("UI");
        }
    }

    public void ResumeGame()
    {
        isMenuOpen = false;
        if (inGameMenuPanel != null) inGameMenuPanel.SetActive(false);

        // Switch back to gameplay controls
        if (playerInput != null)
        {
            playerInput.SwitchCurrentActionMap("Player");
        }
    }

    public void LoadMainMenu(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}