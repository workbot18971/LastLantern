using UnityEngine;
using System.Collections.Generic;
using Unity.Cinemachine;

public class CameraTargetManager : MonoBehaviour
{
    public static CameraTargetManager Instance { get; private set; }

    [Header("Camera References")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private string playerTag = "Player";

    [Header("Alternate Targets")]
    [Tooltip("List of objects the camera can cycle through.")]
    [SerializeField] private List<Transform> alternateTargets = new List<Transform>();

    private Transform playerTransform;
    private int currentTargetIndex = -1;
    private bool isFollowingAlternate = false;

    /// <summary>
    /// Returns true if the camera is currently tracking an alternate target instead of the player.
    /// </summary>
    public bool IsFollowingAlternate => isFollowingAlternate;

    // Cinemachine v3 variables to handle dynamic damping adjustments
    private CinemachinePositionComposer positionComposer;
    private Vector3 originalDamping;
    private bool hasComposer = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (virtualCamera == null)
        {
            virtualCamera = FindAnyObjectByType<CinemachineCamera>();
        }

        // Initialize and cache composer settings for damping
        if (virtualCamera != null)
        {
            positionComposer = virtualCamera.GetComponent<CinemachinePositionComposer>();
            if (positionComposer != null)
            {
                originalDamping = positionComposer.Damping;
                hasComposer = true;
            }
        }

        GameObject player = GameObject.FindWithTag(playerTag);
        if (player != null)
        {
            playerTransform = player.transform;
            ResetToPlayer();
        }
    }

    /// <summary>
    /// Updates the internal player reference when a player is swapped or respawned.
    /// </summary>
    public void UpdatePlayerReference(Transform newPlayerTransform)
    {
        playerTransform = newPlayerTransform;

        // If we are actively following the player, retarget the camera immediately
        if (!isFollowingAlternate)
        {
            SetCameraTarget(newPlayerTransform);
        }
    }

    /// <summary>
    /// Temporarily disables tracking delay (damping) so the camera stays instantly locked.
    /// </summary>
    public void DisableDamping()
    {
        if (hasComposer && positionComposer != null)
        {
            positionComposer.Damping = Vector3.zero;
        }
    }

    /// <summary>
    /// Restores original camera damping settings.
    /// </summary>
    public void RestoreDamping()
    {
        if (hasComposer && positionComposer != null)
        {
            positionComposer.Damping = originalDamping;
        }
    }

    /// <summary>
    /// Switches the camera to focus on the first alternate target.
    /// </summary>
    public void StartFollowingAlternate()
    {
        if (alternateTargets == null || alternateTargets.Count == 0)
        {
            Debug.LogWarning("[CameraTargetManager] No alternate targets assigned in the inspector.");
            return;
        }

        isFollowingAlternate = true;
        currentTargetIndex = 0;
        SetCameraTarget(alternateTargets[currentTargetIndex]);
    }

    /// <summary>
    /// Cycles to the next target. Link this to your UI "Next" Button.
    /// </summary>
    public void NextTarget()
    {
        if (alternateTargets.Count == 0) return;

        isFollowingAlternate = true;
        currentTargetIndex = (currentTargetIndex + 1) % alternateTargets.Count;
        SetCameraTarget(alternateTargets[currentTargetIndex]);
    }

    /// <summary>
    /// Cycles to the previous target. Link this to your UI "Previous" Button.
    /// </summary>
    public void PreviousTarget()
    {
        if (alternateTargets.Count == 0) return;

        isFollowingAlternate = true;
        currentTargetIndex--;
        if (currentTargetIndex < 0)
        {
            currentTargetIndex = alternateTargets.Count - 1;
        }
        SetCameraTarget(alternateTargets[currentTargetIndex]);
    }

    /// <summary>
    /// Returns camera focus back to the player and restores normal tracking delay.
    /// </summary>
    public void ResetToPlayer()
    {
        isFollowingAlternate = false;
        currentTargetIndex = -1;

        // Automatically restore tracking delay on respawn
        RestoreDamping();

        if (playerTransform != null)
        {
            SetCameraTarget(playerTransform);
        }
    }

    private void SetCameraTarget(Transform target)
    {
        if (virtualCamera != null && target != null)
        {
            virtualCamera.Follow = target;
            virtualCamera.LookAt = target;
        }
    }
}