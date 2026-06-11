using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CircleCollider2D))]
public class SpinningWheelTrapController : MonoBehaviour
{
    [Header("Wheel Settings")]
    [Tooltip("The Transform of the wheel graphic. If left empty, it will spin the object this script is attached to.")]
    [SerializeField] private Transform wheelTransform;
    [SerializeField] private float minSpinSpeed = 400f;
    [SerializeField] private float maxSpinSpeed = 800f;
    [SerializeField] private float friction = 150f; // How fast the wheel slows down

    private float currentSpeed = 0f;
    private bool isSpinning = false;
    private List<Collider2D> playersInTrigger = new List<Collider2D>();

    private void Awake()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;

        // Default to this object's transform if a separate wheel graphic isn't assigned
        if (wheelTransform == null)
        {
            wheelTransform = transform;
        }
    }

    private void Update()
    {
        // Manual local activation via proximity (E key)
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            CheckPlayerInteraction();
        }

        // Handle the spinning animation and physics
        if (isSpinning)
        {
            // Spin the wheel. (Change Vector3.forward to Vector3.up if it's a flat 3D wheel)
            wheelTransform.Rotate(Vector3.forward * currentSpeed * Time.deltaTime);

            // Apply friction over time
            currentSpeed -= friction * Time.deltaTime;

            // Stop the wheel when speed hits zero
            if (currentSpeed <= 0)
            {
                currentSpeed = 0;
                isSpinning = false;
                OnSpinComplete();
            }
        }
    }

    private void CheckPlayerInteraction()
    {
        if (playersInTrigger.Count > 0 && !isSpinning)
        {
            // Commenting out the missing network script for now!
            // SpinningWheelTrapNetwork network = GetComponent<SpinningWheelTrapNetwork>();
            // if (network != null)
            //     network.TriggerTrapNetwork();
            // else

            StartSpin(); // This will now just run locally
        }
    }

    // --- CALLED BY TV SYSTEM & TRAP DEBUGGER ---
    public void TriggerTrapRemotely()
    {
        if (!isSpinning)
        {
            Debug.Log($"[SpinningWheelTrapController] on '{gameObject.name}': Trigger sequence initialized remotely.");
            StartSpin();
        }
    }

    private void StartSpin()
    {
        if (isSpinning) return;

        isSpinning = true;
        currentSpeed = Random.Range(minSpinSpeed, maxSpinSpeed);
    }

    private void OnSpinComplete()
    {
        Debug.Log($"[SpinningWheelTrapController] on '{gameObject.name}': The wheel has stopped spinning!");
        // Add your prize or trap consequence logic here!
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