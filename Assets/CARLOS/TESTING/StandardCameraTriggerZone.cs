using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class StandardCameraTriggerZone : MonoBehaviour
{
    [Header("Camera Settings")]
    [Tooltip("The static camera for this specific zone.")]
    [SerializeField] private Camera fixedCamera;

    [Tooltip("The main camera that normally follows the player. If left blank, it will auto-find Camera.main.")]
    [SerializeField] private Camera mainPlayerCamera;

    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "Player";

    private BoxCollider2D zone;
    private bool isCameraActive = false;
    private Transform playerTransform;

    private void Awake()
    {
        zone = GetComponent<BoxCollider2D>();
        zone.isTrigger = true;

        // Auto-find main camera if you forget to assign it in the Inspector
        if (mainPlayerCamera == null)
        {
            mainPlayerCamera = Camera.main;
        }

        if (fixedCamera == null)
        {
            Debug.LogError($"[StandardCameraTriggerZone] ERROR: No fixed camera assigned on '{gameObject.name}'!");
        }
        else
        {
            // Ensure the fixed camera starts turned off
            fixedCamera.enabled = false;

            // Turn off its AudioListener to prevent Unity warnings
            AudioListener fixedAudio = fixedCamera.GetComponent<AudioListener>();
            if (fixedAudio != null) fixedAudio.enabled = false;

            Debug.Log($"[StandardCameraTriggerZone] Setup OK. '{fixedCamera.name}' disabled on start.");
        }

        if (mainPlayerCamera == null)
        {
            Debug.LogError($"[StandardCameraTriggerZone] ERROR: Could not find Main Player Camera!");
        }
    }

    private void Update()
    {
        if (!isCameraActive || playerTransform == null) return;

        // Failsafe 1: If the teleport script temporarily disables the player
        if (!playerTransform.gameObject.activeInHierarchy)
        {
            Debug.LogWarning("[StandardCameraTriggerZone] Player became inactive in hierarchy. Exiting zone.");
            ExitZone();
            return;
        }

        // Failsafe 2: Pure math 2D bounds check. Ignores physics engine quirks.
        Vector3 playerPos = playerTransform.position;
        Bounds b = zone.bounds;

        bool isInsideX = playerPos.x >= b.min.x && playerPos.x <= b.max.x;
        bool isInsideY = playerPos.y >= b.min.y && playerPos.y <= b.max.y;

        if (!isInsideX || !isInsideY)
        {
            Debug.Log("[StandardCameraTriggerZone] Player mathematically left the bounds. Exiting zone.");
            ExitZone();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[StandardCameraTriggerZone] Something entered the trigger: '{other.gameObject.name}' with Tag: '{other.tag}'");

        if (other.CompareTag(playerTag))
        {
            Debug.Log("[StandardCameraTriggerZone] Player detected entering! Activating fixed camera.");
            playerTransform = other.transform;
            SetCamera(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            Debug.Log("[StandardCameraTriggerZone] Player triggered a normal physics exit. Deactivating fixed camera.");
            ExitZone();
        }
    }

    private void ExitZone()
    {
        SetCamera(false);
        playerTransform = null;
    }

    private void SetCamera(bool active)
    {
        if (isCameraActive == active) return; // Prevent spamming

        isCameraActive = active;

        if (fixedCamera != null && mainPlayerCamera != null)
        {
            // Toggle the camera components
            fixedCamera.enabled = active;
            mainPlayerCamera.enabled = !active;

            // Safely toggle the AudioListeners so you don't get overlapping audio errors
            AudioListener fixedAudio = fixedCamera.GetComponent<AudioListener>();
            AudioListener mainAudio = mainPlayerCamera.GetComponent<AudioListener>();

            if (fixedAudio != null) fixedAudio.enabled = active;
            if (mainAudio != null) mainAudio.enabled = !active;

            Debug.Log($"[StandardCameraTriggerZone] Switched to {(active ? fixedCamera.name : mainPlayerCamera.name)}");
        }
    }
}