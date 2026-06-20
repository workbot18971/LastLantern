using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class FloorTrapController : MonoBehaviour, IInteractable
{
    [Header("Trapdoor Settings")]
    [SerializeField] private LayerMask groundLayerToIgnore;

    [Tooltip("How many seconds the player falls and has inputs disabled before restoring them.")]
    [SerializeField] private float collisionDisableDuration = 1.5f;

    [Header("Visual Sprites")]
    [Tooltip("Drag the first sprite GameObject here")]
    [SerializeField] private GameObject trapSprite1;

    [Tooltip("Drag the second sprite GameObject here")]
    [SerializeField] private GameObject trapSprite2;

    [Tooltip("How many seconds the sprites stay visible before going away")]
    [SerializeField] private float visibleDuration = 2f;

    private bool isTrapdoorActive = false;
    private List<Collider2D> playersInTrigger = new List<Collider2D>();

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;

        // Ensure the sprites are hidden when the game starts
        if (trapSprite1 != null) trapSprite1.SetActive(false);
        if (trapSprite2 != null) trapSprite2.SetActive(false);
    }

    /// <summary>
    /// Called by the PlayerInteractionDetector when the player presses the interaction button.
    /// </summary>
    public void Interact()
    {
        if (!isTrapdoorActive)
        {
            ActivateTrapdoor();
        }
    }

    // --- CALLED BY TV SYSTEM & TRAP DEBUGGER ---
    public void TriggerTrapRemotely()
    {
        if (!isTrapdoorActive)
        {
            Debug.Log($"[TrapdoorController] on '{gameObject.name}': Trigger sequence initialized remotely.");
            ActivateTrapdoor();
        }
    }

    private void ActivateTrapdoor()
    {
        isTrapdoorActive = true;

        if (trapSprite1 != null) trapSprite1.SetActive(true);
        if (trapSprite2 != null) trapSprite2.SetActive(true);

        DropAllPlayersInside();
        StartCoroutine(HideSpritesAfterDelay());
    }

    private IEnumerator HideSpritesAfterDelay()
    {
        yield return new WaitForSeconds(visibleDuration);

        if (trapSprite1 != null) trapSprite1.SetActive(false);
        if (trapSprite2 != null) trapSprite2.SetActive(false);

        isTrapdoorActive = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!playersInTrigger.Contains(collision))
            {
                playersInTrigger.Add(collision);
            }

            if (isTrapdoorActive)
            {
                DropPlayer(collision);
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

    private void DropAllPlayersInside()
    {
        // Copying the list temporarily avoids issues if the list is modified while iterating
        List<Collider2D> activePlayers = new List<Collider2D>(playersInTrigger);
        foreach (Collider2D playerCol in activePlayers)
        {
            DropPlayer(playerCol);
        }
    }

    private void DropPlayer(Collider2D playerCol)
    {
        if (playerCol != null)
        {
            StartCoroutine(DropPlayerRoutine(playerCol));
        }
    }

    private IEnumerator DropPlayerRoutine(Collider2D playerCol)
    {
        if (playerCol == null) yield break;

        // Find the Rigidbody2D to make sure we grab all associated colliders
        Rigidbody2D rb = playerCol.attachedRigidbody;
        if (rb == null)
        {
            rb = playerCol.GetComponent<Rigidbody2D>();
        }

        if (rb == null) yield break;

        // 1. Get all colliders attached to this player's Rigidbody
        List<Collider2D> playerColliders = new List<Collider2D>();
        rb.GetAttachedColliders(playerColliders);

        // 2. Disable collisions for ALL of those colliders, and disable input
        foreach (Collider2D col in playerColliders)
        {
            if (col != null)
            {
                col.excludeLayers |= groundLayerToIgnore;
            }
        }

        PlayerInput playerInput = rb.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            playerInput.enabled = false;
        }

        // Set X velocity to 0f to kill horizontal momentum, ensuring a straight drop
        rb.linearVelocity = new Vector2(0f, -1f);

        // 3. Wait for your customizable duration
        yield return new WaitForSeconds(collisionDisableDuration);

        // 4. Restore collisions and input
        if (rb != null)
        {
            // Re-fetch in case colliders changed, and restore them
            rb.GetAttachedColliders(playerColliders);
            foreach (Collider2D col in playerColliders)
            {
                if (col != null)
                {
                    col.excludeLayers &= ~groundLayerToIgnore;
                }
            }
        }

        if (playerInput != null)
        {
            playerInput.enabled = true;
        }
    }
}