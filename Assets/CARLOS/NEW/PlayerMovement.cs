using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private Animator animator;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (inputBroker == null) return;

        // 1. Set the Animator's Float parameter based on movement
        if (animator != null)
        {
            // 'Mathf.Abs' converts negative values to positive so walking left or right works the same way
            animator.SetFloat("Speed", Mathf.Abs(inputBroker.MoveInput.x));
        }
    }

    private void FixedUpdate()
    {
        if (inputBroker == null) return;

        // 2. Read the continuous input direction
        Vector2 moveDirection = inputBroker.MoveInput;

        // 3. Apply physics velocity to move the Rigidbody2D
        rb.linearVelocity = new Vector2(moveDirection.x * speed, rb.linearVelocity.y);
    }
}