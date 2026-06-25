/*
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Cinemachine;

[RequireComponent(typeof(Rigidbody2D))]
public class RollingCubeController2D : MonoBehaviour
{
    [Header("Motorized Movement Settings")]
    [Tooltip("How much rotational force is applied to roll the cube.")]
    [SerializeField] private float rollTorque = 30f; // Increased slightly for better flip
    [Tooltip("Lower this if the cube 'peels out' and spins in place without moving.")]
    [SerializeField] private float maxRollSpeed = 600f;
    [SerializeField] private float jumpForce = 12f;
    [Tooltip("How aggressively the cube stops sliding and spinning.")]
    [SerializeField] private float brakingFriction = 10f; // Higher means it stops faster

    [Header("Interaction & Cameras")]
    [SerializeField] private CinemachineCamera vCam;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionForce = 10f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isGrounded;
    private bool isEnteringDoor = false;
    private DoorInteract currentDoor;

    public bool IsDead { get; private set; } = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.None;
    }

    void FixedUpdate()
    {
        if (IsDead || isEnteringDoor) return;

        // 1. APPLY MOTOR TORQUE (FLIPPING)
        if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            rb.AddTorque(-moveInput.x * rollTorque);
        }
        // 2. THE ANTI-SLIP BRAKES
        else if (isGrounded)
        {
            // Stop the spinning
            rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0, Time.fixedDeltaTime * brakingFriction);

            // CRITICAL FIX: Stop the sliding! Force horizontal speed to 0 so it can't glide on its stomach.
            rb.linearVelocity = new Vector2(
                Mathf.Lerp(rb.linearVelocity.x, 0, Time.fixedDeltaTime * brakingFriction),
                rb.linearVelocity.y
            );
        }

        // 3. CLAMP MAX SPEED to prevent peeling out
        rb.angularVelocity = Mathf.Clamp(rb.angularVelocity, -maxRollSpeed, maxRollSpeed);
    }

    private void OnMove(InputValue value)
    {
        if (isEnteringDoor || IsDead) return;
        moveInput = value.Get<Vector2>();
    }

    private void OnJump()
    {
        if (isGrounded && !isEnteringDoor && !IsDead)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void OnQuickInteract(InputValue value)
    {
        if (value.isPressed && currentDoor != null && isGrounded && !isEnteringDoor && !IsDead)
        {
            StartCoroutine(EnterDoorRoutine());
        }
    }

    private void OnEmote1(InputValue value) { if (value.isPressed) Debug.Log("Emote 1"); }
    private void OnEmote2(InputValue value) { if (value.isPressed) Debug.Log("Emote 2"); }
    private void OnEmote3(InputValue value) { if (value.isPressed) Debug.Log("Emote 3"); }

    public void TriggerDeath()
    {
        if (IsDead) return;
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        IsDead = true;
        moveInput = Vector2.zero;
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        rb.bodyType = RigidbodyType2D.Static;

        if (explosionPrefab != null)
        {
            GameObject debris = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Rigidbody2D debrisRb = debris.GetComponent<Rigidbody2D>();

            if (debrisRb != null)
            {
                Vector2 boomForce = new Vector2(Random.Range(-1f, 1f), 1f).normalized * explosionForce;
                debrisRb.AddForce(boomForce, ForceMode2D.Impulse);
                debrisRb.AddTorque(Random.Range(-50f, 50f));
            }

            if (vCam != null) vCam.Follow = debris.transform;
        }
        yield return new WaitForSeconds(2f);
    }

    private IEnumerator EnterDoorRoutine()
    {
        isEnteringDoor = true;
        moveInput = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(0.5f);

        if (currentDoor != null && currentDoor.destination != null)
        {
            transform.position = currentDoor.destination.position;
            transform.rotation = Quaternion.identity;
        }
        isEnteringDoor = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND")) isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND")) isGrounded = false;
    }

    private void OnTriggerEnter2D(Collider2D collision) { if (collision.CompareTag("Door")) currentDoor = collision.GetComponent<DoorInteract>(); }
    private void OnTriggerExit2D(Collider2D collision) { if (collision.CompareTag("Door")) currentDoor = null; }
}
*/