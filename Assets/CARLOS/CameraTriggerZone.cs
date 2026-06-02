using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(BoxCollider2D))]
public class CameraTriggerZone : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private CinemachineCamera fixedVirtualCamera;
    [SerializeField] private int activePriority = 20;

    [Tooltip("Make sure your Main Player Camera has a priority HIGHER than this number!")]
    [SerializeField] private int inactivePriority = 0;

    [Header("Trigger Settings")]
    [SerializeField] private string playerTag = "Player";

    private BoxCollider2D zone;
    private bool isCameraActive = false;
    private Transform playerTransform;

    private void Awake()
    {
        zone = GetComponent<BoxCollider2D>();
        zone.isTrigger = true;

        if (fixedVirtualCamera == null)
            Debug.LogWarning($"[CameraTriggerZone] No camera assigned on '{gameObject.name}'.");
        else
            fixedVirtualCamera.Priority = inactivePriority;
    }

    private void Update()
    {
        if (!isCameraActive || playerTransform == null) return;

        // Failsafe 1: If the teleport script temporarily disables the player
        if (!playerTransform.gameObject.activeInHierarchy)
        {
            ExitZone();
            return;
        }

        // Failsafe 2: Pure math 2D bounds check. Ignores Z-axis and physics engine quirks entirely.
        Vector3 playerPos = playerTransform.position;
        Bounds b = zone.bounds;

        bool isInsideX = playerPos.x >= b.min.x && playerPos.x <= b.max.x;
        bool isInsideY = playerPos.y >= b.min.y && playerPos.y <= b.max.y;

        if (!isInsideX || !isInsideY)
        {
            ExitZone();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerTransform = other.transform;
            SetCamera(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Still keep this for normal walking out of the zone
        if (other.CompareTag(playerTag))
        {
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
        isCameraActive = active;
        if (fixedVirtualCamera != null)
            fixedVirtualCamera.Priority = active ? activePriority : inactivePriority;
    }
}