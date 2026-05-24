using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class FallingCeilingTrapController : MonoBehaviour
{
    [Header("Ceiling Settings")]
    [Tooltip("The Rigidbody2D of the falling ceiling section.")]
    [SerializeField] private Rigidbody2D ceilingRigidbody;

    [Tooltip("Optional initial downward force to slam the ceiling down faster.")]
    [SerializeField] private float downwardForce = 0f;

    private bool isTrapActive = false;
    private List<Collider2D> playersInTrigger = new List<Collider2D>();

    private void Awake()
    {
        // Set the detection zone to be a trigger
        GetComponent<BoxCollider2D>().isTrigger = true;

        // Ensure the ceiling stays in place when the game starts
        if (ceilingRigidbody != null)
        {
            ceilingRigidbody.bodyType = RigidbodyType2D.Kinematic;
            ceilingRigidbody.linearVelocity = Vector2.zero;
        }
        else
        {
            Debug.LogWarning($"[FallingCeilingTrapController] on '{gameObject.name}': Ceiling Rigidbody is missing! Please assign it in the inspector.");
        }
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
        if (playersInTrigger.Count > 0 && !isTrapActive)
        {
            ReleaseCeiling();
        }
    }

    // --- CALLED BY TV SYSTEM & TRAP DEBUGGER ---
    public void TriggerTrapRemotely()
    {
        if (!isTrapActive)
        {
            Debug.Log($"[FallingCeilingTrapController] on '{gameObject.name}': Trigger sequence initialized remotely.");
            ReleaseCeiling();
        }
    }

    private void ReleaseCeiling()
    {
        if (ceilingRigidbody == null) return;

        isTrapActive = true;

        // Turn on physics so the ceiling drops
        ceilingRigidbody.bodyType = RigidbodyType2D.Dynamic;

        if (downwardForce > 0f)
        {
            ceilingRigidbody.AddForce(Vector2.down * downwardForce, ForceMode2D.Impulse);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!playersInTrigger.Contains(collision))
            {
                playersInTrigger.Add(collision);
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