using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class ProjectileTrapLauncher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Firing Modes")]
    [Tooltip("If true, the launcher fires continuously at the specified rate.")]
    [SerializeField] private bool autoFire = false;
    [SerializeField] private float fireRate = 2f;

    [Tooltip("If true, the launcher fires immediately when a player enters its trigger zone.")]
    [SerializeField] private bool fireOnTriggerEnter = true;

    [Tooltip("If true, the launcher fires when the player is inside the zone and presses the interaction key.")]
    [SerializeField] private bool fireOnInteraction = false;

    [Header("State")]
    [SerializeField] private bool isSingleUse = false;

    private float fireTimer;
    private bool isTrapSpent = false;
    private BoxCollider2D boxCollider;
    private readonly List<Collider2D> playersInTrigger = new();

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = true;

        if (firePoint == null)
        {
            firePoint = transform;
        }
    }

    private void Update()
    {
        if (isTrapSpent) return;

        // Handle Auto-Firing
        if (autoFire)
        {
            fireTimer += Time.deltaTime;
            if (fireTimer >= fireRate)
            {
                fireTimer = 0f;
                FireProjectile();
            }
        }

        // Handle Keypress Interaction
        if (fireOnInteraction && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (playersInTrigger.Count > 0)
            {
                TriggerTrapRemotely();
            }
        }
    }

    /// <summary>
    /// Public method to trigger the trap remotely from other scripts or events.
    /// </summary>
    public void TriggerTrapRemotely()
    {
        if (isTrapSpent) return;

        FireProjectile();

        if (isSingleUse)
        {
            isTrapSpent = true;
        }
    }

    private void FireProjectile()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning($"[ProjectileTrapLauncher] '{name}': No projectile prefab assigned.");
            return;
        }

        Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    }

    // -----------------------------------------------------------------------
    //  TRIGGER DETECTION
    // -----------------------------------------------------------------------

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTrapSpent) return;

        if (collision.CompareTag("Player"))
        {
            if (!playersInTrigger.Contains(collision))
            {
                playersInTrigger.Add(collision);
            }

            if (fireOnTriggerEnter)
            {
                TriggerTrapRemotely();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playersInTrigger.Remove(collision);
        }
    }
}