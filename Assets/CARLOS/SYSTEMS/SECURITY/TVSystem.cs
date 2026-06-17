using UnityEngine;
using UnityEngine.Events;

public class TVSystem : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private RenderTexture tvRenderTexture;
    [SerializeField] private Camera[] feedCameras;
    [SerializeField] private Renderer tvScreenRenderer;

    [Header("Traps Setup")]
    [Tooltip("Click the '+' button. Element 0 matches Camera 0. Drag your trap GameObject in, and select its Trigger method.")]
    [SerializeField] private UnityEvent[] linkedTraps;

    [Header("Input Settings")]
    [SerializeField] private string playerTag = "Player";

    private int currentCamIndex = 0;
    private PlayerInputBroker activeInputBroker;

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

    void CycleCamera()
    {
        if (feedCameras.Length == 0) return;

        if (feedCameras[currentCamIndex] != null)
            feedCameras[currentCamIndex].gameObject.SetActive(false);

        currentCamIndex = (currentCamIndex + 1) % feedCameras.Length;

        if (feedCameras[currentCamIndex] != null)
            feedCameras[currentCamIndex].gameObject.SetActive(true);

        Debug.Log($"TVSystem: Cycled to Camera index {currentCamIndex}");
    }

    void FireCurrentTrap()
    {
        if (linkedTraps.Length > 0 && currentCamIndex < linkedTraps.Length)
        {
            linkedTraps[currentCamIndex]?.Invoke();
            Debug.Log($"TVSystem: Fired trap event on camera {currentCamIndex}!");
        }
        else
        {
            Debug.LogWarning("TVSystem: Linked Traps array does not match the current camera index!");
        }
    }

    // ==========================================
    // BROKER SUBSCRIPTIONS
    // ==========================================

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            activeInputBroker = collision.GetComponent<PlayerInputBroker>();
            if (activeInputBroker == null)
            {
                activeInputBroker = collision.GetComponentInParent<PlayerInputBroker>();
            }

            if (activeInputBroker != null)
            {
                // Subscribe to broker events while inside the TV trigger zone
                activeInputBroker.OnInteractPressed += CycleCamera;
                activeInputBroker.OnExecutePressed += FireCurrentTrap;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            if (activeInputBroker != null)
            {
                // Unsubscribe to prevent memory leaks and unexpected input execution
                activeInputBroker.OnInteractPressed -= CycleCamera;
                activeInputBroker.OnExecutePressed -= FireCurrentTrap;
                activeInputBroker = null;
            }
        }
    }
}