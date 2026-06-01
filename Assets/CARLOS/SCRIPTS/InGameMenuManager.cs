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

    [Header("Input Action Names")]
    [Tooltip("The exact name of the pause action in your Player action map.")]
    [SerializeField] private string playerEscapeAction = "Escape";
    [Tooltip("The exact name of the pause action in your UI action map.")]
    [SerializeField] private string uiEscapeAction = "Escape";

    private PlayerInput currentPlayerInput;
    private bool isMenuOpen = false;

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
        // If the cached reference went null (player was destroyed/swapped),
        // find the new one and re-subscribe automatically.
        if (currentPlayerInput == null)
            RefreshPlayerReference();
    }

    private void OnDisable()
    {
        Unsubscribe(currentPlayerInput);
    }

    // -----------------------------------------------------------------------
    //  PLAYER REFERENCE
    // -----------------------------------------------------------------------

    /// <summary>
    /// Finds the current player by tag, subscribes to its input actions,
    /// and switches to the correct action map for the current menu state.
    /// Safe to call at any time — call this from the replacement prefab's
    /// Start() or Awake() if you want an instant handoff instead of waiting
    /// for the next Update() poll.
    /// </summary>
    public void RefreshPlayerReference()
    {
        // Unsubscribe from the old player first to avoid duplicate listeners.
        Unsubscribe(currentPlayerInput);
        currentPlayerInput = null;

        GameObject playerObject = GameObject.FindWithTag(playerTag);
        if (playerObject == null)
        {
            Debug.LogWarning($"[InGameMenuManager] No GameObject with tag '{playerTag}' found.");
            return;
        }

        currentPlayerInput = playerObject.GetComponent<PlayerInput>();
        if (currentPlayerInput == null)
        {
            Debug.LogWarning($"[InGameMenuManager] Found '{playerObject.name}' but it has no PlayerInput component.");
            return;
        }

        Subscribe(currentPlayerInput);

        // Restore the correct action map to match the current menu state.
        currentPlayerInput.SwitchCurrentActionMap(isMenuOpen ? "UI" : "Player");

        Debug.Log($"[InGameMenuManager] Now tracking player: '{playerObject.name}'.");
    }

    // -----------------------------------------------------------------------
    //  INPUT SUBSCRIPTION
    // -----------------------------------------------------------------------

    private void Subscribe(PlayerInput input)
    {
        if (input == null) return;

        InputAction playerAction = input.actions.FindActionMap("Player")?.FindAction(playerEscapeAction);
        InputAction uiAction = input.actions.FindActionMap("UI")?.FindAction(uiEscapeAction);

        if (playerAction != null) playerAction.performed += OnEscapePressed;
        if (uiAction != null) uiAction.performed += OnEscapePressed;
    }

    private void Unsubscribe(PlayerInput input)
    {
        if (input == null) return;

        InputAction playerAction = input.actions.FindActionMap("Player")?.FindAction(playerEscapeAction);
        InputAction uiAction = input.actions.FindActionMap("UI")?.FindAction(uiEscapeAction);

        if (playerAction != null) playerAction.performed -= OnEscapePressed;
        if (uiAction != null) uiAction.performed -= OnEscapePressed;
    }

    private void OnEscapePressed(InputAction.CallbackContext context)
    {
        ToggleMenu();
    }

    // -----------------------------------------------------------------------
    //  MENU CONTROL
    // -----------------------------------------------------------------------

    public void ToggleMenu()
    {
        if (isMenuOpen) ResumeGame();
        else OpenMenu();
    }

    public void OpenMenu()
    {
        isMenuOpen = true;

        if (inGameMenuPanel != null)
            inGameMenuPanel.SetActive(true);

        currentPlayerInput?.SwitchCurrentActionMap("UI");
    }

    public void ResumeGame()
    {
        isMenuOpen = false;

        if (inGameMenuPanel != null)
            inGameMenuPanel.SetActive(false);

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