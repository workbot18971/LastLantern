using UnityEngine;
using UnityEngine.InputSystem; // Keeps the New Input System support for the 'E' key
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider2D))]
public class TrapdoorController : MonoBehaviour
{
    [Header("Trapdoor Settings")]
    [SerializeField] private LayerMask groundLayerToIgnore;

    private bool isTrapdoorActive = false;
    private List<Collider2D> playersInTrigger = new List<Collider2D>();

    private void Awake()
    {
        // Forces the BoxCollider2D to be a trigger zone
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void Update()
    {
        // Direct polling check via the New Input System
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            CheckPlayerInteraction();
        }
    }

    private void CheckPlayerInteraction()
    {
        // Since it's single-player, if any player collider is inside the zone, trigger it
        if (playersInTrigger.Count > 0)
        {
            Debug.Log("[Trapdoor] Player pressed 'E' inside trigger. Opening trapdoor.");
            ActivateTrapdoor();
        }
    }

    private void ActivateTrapdoor()
    {
        isTrapdoorActive = true;
        DropAllPlayersInside();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!playersInTrigger.Contains(collision))
            {
                playersInTrigger.Add(collision);
            }

            // If the trapdoor was already opened previously, drop the player instantly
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
            // Tells the player's collider to stop hitting the specified Ground layer(s)
            playerCol.excludeLayers |= groundLayerToIgnore;

            // Give the physics engine a slight downward nudge to immediately register the drop
            Rigidbody2D rb = playerCol.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Note: If using an older Unity version, change 'linearVelocity' to 'velocity'
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -1f);
            }
        }
    }

    private void RestorePlayerCollision(Collider2D playerCol)
    {
        if (playerCol != null)
        {
            // Clears the exclusion so the player can collide with the ground again
            playerCol.excludeLayers &= ~groundLayerToIgnore;
        }
    }
}