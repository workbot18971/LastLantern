using UnityEngine;
using UnityEngine.Events; // <-- THIS IS THE MAGIC BULLET
using UnityEngine.InputSystem;

public class TVSystem : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private RenderTexture tvRenderTexture;
    [SerializeField] private Camera[] feedCameras;
    [SerializeField] private Renderer tvScreenRenderer;

    [Header("Traps Setup")]
    [Tooltip("Click the '+' button. Element 0 matches Camera 0. Drag your trap GameObject in, and select its Trigger method.")]
    [SerializeField] private UnityEvent[] linkedTraps; // <-- CHANGED TO UNITY EVENTS

    [Header("Input Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string interactActionName = "Interact";
    [SerializeField] private string fireActionName = "FireTrap";

    private int currentCamIndex = 0;
    private bool playerIsInside = false;

    private InputAction interactAction;
    private InputAction fireAction;

    void Start()
    {
        if (feedCameras.Length == 0 || tvRenderTexture == null || tvScreenRenderer == null)
        {
            Debug.LogError("TVSystem: Missing assignments in inspector!", this);
            return;
        }
        tvScreenRenderer.material.mainTexture = tvRenderTexture;
        InitializeCameras();
    }

    void InitializeCameras()
    {
        for (int i = 0; i < feedCameras.Length; i++)
        {
            if (feedCameras[i] != null)
            {
                feedCameras[i].targetTexture = tvRenderTexture;
                feedCameras[i].gameObject.SetActive(false);
            }
        }
        if (feedCameras.Length > 0 && feedCameras[0] != null)
        {
            feedCameras[0].gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (playerIsInside)
        {
            // Cycle Camera check
            if (interactAction != null && interactAction.WasPressedThisFrame())
            {
                Debug.Log("TVSystem: Interact input detected! Cycling camera.");
                CycleCamera();
            }

            // Fire Trap check via Input Action
            bool firePressed = (fireAction != null && fireAction.WasPressedThisFrame());

            // Failsafe hardcoded 'P' key
            if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
            {
                firePressed = true;
            }

            if (firePressed)
            {
                Debug.Log("TVSystem: Fire input detected! Attempting to trigger trap.");
                FireCurrentTrap();
            }
        }
    }

    void CycleCamera()
    {
        if (feedCameras.Length == 0) return;

        if (feedCameras[currentCamIndex] != null)
            feedCameras[currentCamIndex].gameObject.SetActive(false);

        currentCamIndex = (currentCamIndex + 1) % feedCameras.Length;

        if (feedCameras[currentCamIndex] != null)
            feedCameras[currentCamIndex].gameObject.SetActive(true);
    }

    void FireCurrentTrap()
    {
        // Ensure there are events in the array and the index is valid
        if (linkedTraps.Length > 0 && currentCamIndex < linkedTraps.Length)
        {
            // Invoke() fires whatever you set up in the Unity Inspector!
            linkedTraps[currentCamIndex]?.Invoke();
            Debug.Log($"TVSystem: Fired trap event on camera {currentCamIndex}!");
        }
        else
        {
            Debug.LogWarning("TVSystem: Linked Traps array doesn't match the number of cameras!");
        }
    }

    // -- TRIGGER DIAGNOSTICS --
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerIsInside = true;

            PlayerInput playerInput = collision.GetComponent<PlayerInput>();
            if (playerInput == null)
            {
                playerInput = collision.GetComponentInParent<PlayerInput>();
            }

            if (playerInput != null)
            {
                interactAction = playerInput.actions.FindAction(interactActionName);
                fireAction = playerInput.actions.FindAction(fireActionName);

                if (fireAction == null)
                {
                    Debug.LogWarning($"TVSystem: Couldn't find action '{fireActionName}'. Defaulting to hardcoded 'P' key.");
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerIsInside = false;
            interactAction = null;
            fireAction = null;
        }
    }
}