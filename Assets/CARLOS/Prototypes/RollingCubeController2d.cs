using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RollingCubeController2D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputBroker inputBroker;

    [Header("Motorized Movement Settings")]
    [Tooltip("How much rotational force is applied to roll the cube.")]
    [SerializeField] private float rollTorque = 30f;
    [Tooltip("Lower this if the cube spins in place without moving forward.")]
    [SerializeField] private float maxRollSpeed = 600f;
    [Tooltip("How aggressively the cube stops sliding and spinning when input stops.")]
    [SerializeField] private float brakingFriction = 10f;

    private Rigidbody2D rb;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (inputBroker == null)
        {
            inputBroker = GetComponentInChildren<PlayerInputBroker>();
        }
    }

    private void FixedUpdate()
    {
        if (inputBroker == null) return;

        Vector2 moveInput = inputBroker.MoveInput;

        // 1. Apply rotational force based on input
        if (Mathf.Abs(moveInput.x) > 0.1f)
        {
            rb.AddTorque(-moveInput.x * rollTorque);
        }
        // 2. Apply braking friction if grounded and no input is active
        else if (isGrounded)
        {
            // Slow down the spinning
            rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0, Time.fixedDeltaTime * brakingFriction);

            // Slow down horizontal sliding
            rb.linearVelocity = new Vector2(
                Mathf.Lerp(rb.linearVelocity.x, 0, Time.fixedDeltaTime * brakingFriction),
                rb.linearVelocity.y
            );
        }

        // 3. Clamp angular velocity
        rb.angularVelocity = Mathf.Clamp(rb.angularVelocity, -maxRollSpeed, maxRollSpeed);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND"))
            isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("GROUND"))
            isGrounded = false;
    }
}