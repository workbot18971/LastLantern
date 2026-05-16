using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections; // Required for using Coroutines (timers)

[RequireComponent(typeof(BoxCollider2D))]
public class TrapdoorController : MonoBehaviour
{
    [Header("Trapdoor Settings")]
    [SerializeField] private LayerMask groundLayerToIgnore;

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

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            CheckPlayerInteraction();
        }
    }

    private void CheckPlayerInteraction()
    {
        // Only allow activation if a player is inside and the trap isn't already running
        if (playersInTrigger.Count > 0 && !isTrapdoorActive)
        {
            ActivateTrapdoor();
        }
    }

    private void ActivateTrapdoor()
    {
        isTrapdoorActive = true;

        // 1. Enable the two sprites
        if (trapSprite1 != null) trapSprite1.SetActive(true);
        if (trapSprite2 != null) trapSprite2.SetActive(true);

        // 2. Drop the player
        DropAllPlayersInside();

        // 3. Start the timer to make the sprites go away
        StartCoroutine(HideSpritesAfterDelay());
    }

    private IEnumerator HideSpritesAfterDelay()
    {
        // Wait for the specified amount of seconds
        yield return new WaitForSeconds(visibleDuration);

        // Make the sprites go away (disable them)
        if (trapSprite1 != null) trapSprite1.SetActive(false);
        if (trapSprite2 != null) trapSprite2.SetActive(false);

        // OPTIONAL: Uncomment the line below if you want the trap to reset 
        // so it can be activated again later.
        // isTrapdoorActive = false;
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
            RestorePlayerCollision(collision);
        }
    }

    private void DropAllPlayersInside()
    {
        foreach (Collider2D playerCol in playersInTrigger)
        {
            DropPlayer(playerCol);
        }
    }

    private void DropPlayer(Collider2D playerCol)
    {
        if (playerCol != null)
        {
            playerCol.excludeLayers |= groundLayerToIgnore;

            Rigidbody2D rb = playerCol.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -1f);
            }
        }
    }

    private void RestorePlayerCollision(Collider2D playerCol)
    {
        if (playerCol != null)
        {
            playerCol.excludeLayers &= ~groundLayerToIgnore;
        }
    }
}