using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CircleCollider2D))]
public class FallingBallTrapController : MonoBehaviour
{
    [Header("Ball Settings")]
    [Tooltip("The Rigidbody2D of the pre-placed ball trap.")]
    [SerializeField] private Rigidbody2D ballRigidbody;

    [Tooltip("Optional initial downward force to give the ball a kick when dropped.")]
    [SerializeField] private float downwardForce = 0f;

    private bool isTrapActive = false;
    private List<Collider2D> playersInTrigger = new List<Collider2D>();

    private void Awake()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;

        // Ensure the ball doesn't fall when the game starts
        if (ballRigidbody != null)
        {
            ballRigidbody.bodyType = RigidbodyType2D.Kinematic;
            ballRigidbody.linearVelocity = Vector2.zero;
        }
        else
        {
            Debug.LogWarning($"[FallingBallTrapController] on '{gameObject.name}': Ball Rigidbody is missing! Please assign it in the inspector.");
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
            FallingBallTrapNetwork network = GetComponent<FallingBallTrapNetwork>();
            if (network != null)
                network.TriggerTrapNetwork();
            else
                ReleaseBall(); // fallback for single player
        }
    }

    // --- CALLED BY TV SYSTEM & TRAP DEBUGGER ---
    public void TriggerTrapRemotely()
    {
        if (!isTrapActive)
        {
            Debug.Log($"[FallingBallTrapController] on '{gameObject.name}': Trigger sequence initialized remotely.");
            ReleaseBall();
        }
    }

    private void ReleaseBall()
    {
        if (ballRigidbody == null) return;

        isTrapActive = true;

        // Wake up the physics so the ball falls
        ballRigidbody.bodyType = RigidbodyType2D.Dynamic;

        if (downwardForce > 0f)
        {
            ballRigidbody.AddForce(Vector2.down * downwardForce, ForceMode2D.Impulse);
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