using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class FloorTrapController : MonoBehaviour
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
        // Manual local activation via proximity (E key)
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            CheckPlayerInteraction();
        }
    }

    private void CheckPlayerInteraction()
    {
        if (playersInTrigger.Count > 0 && !isTrapdoorActive)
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