using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerMovement_A : NetworkBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        GetComponent<PlayerInput>().enabled = false;
    }

    public override void OnNetworkSpawn()
    {
        rb = GetComponent<Rigidbody2D>();

        if (IsOwner)
        {
            GetComponent<PlayerInput>().enabled = true;
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            Destroy(GetComponent<PlayerInput>());
        }
    }

    void OnMove(InputValue value)
    {
        if (!IsOwner) return;
        moveInput = value.Get<Vector2>();
    }

    void OnJump()
    {
        if (!IsOwner) return;
        if (Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
    
    void FixedUpdate()
    {
        if (!IsOwner) return;
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
}