using UnityEngine;
using System.Collections.Generic;

public class SimpleElevator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float distance = 5f;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private Vector3 previousPosition;
    private bool isPlayerOn;

    // We use a list in case you want enemies or items to ride it too!
    private List<Rigidbody2D> passengers = new List<Rigidbody2D>();

    void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition + (Vector3.up * distance);
        previousPosition = startPosition;
    }

    void FixedUpdate()
    {
        // 1. Determine where we are going
        Vector3 destination = isPlayerOn ? targetPosition : startPosition;

        // 2. Move the elevator
        transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.fixedDeltaTime);

        // 3. Calculate how much we moved this frame
        Vector3 moveDelta = transform.position - previousPosition;

        // 4. Move every passenger by that same amount
        foreach (Rigidbody2D rb in passengers)
        {
            if (rb != null)
            {
                rb.position += (Vector2)moveDelta;
            }
        }

        // Record position for the next frame
        previousPosition = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only pick up the passenger if they land ON TOP (normal.y < 0)
        if (collision.gameObject.CompareTag("Player") && collision.contacts[0].normal.y < -0.5f)
        {
            isPlayerOn = true;
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (!passengers.Contains(rb)) passengers.Add(rb);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerOn = false;
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (passengers.Contains(rb)) passengers.Remove(rb);
        }
    }
}