using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FloatBeforeGrab : MonoBehaviour
{
    [Tooltip("The gravity scale applied to the object after the player drops it.")]
    [SerializeField] private float droppedGravityScale = 1f;

    [Header("Initial Drag Settings")]
    [Tooltip("High drag stops the object from sliding indefinitely when bumped.")]
    [SerializeField] private float temporaryLinearDrag = 10f;
    [Tooltip("High angular drag stops the object from spinning indefinitely when bumped.")]
    [SerializeField] private float temporaryAngularDrag = 10f;

    private Rigidbody2D rb;
    private bool isWaitingForFirstGrab = true;
    private bool wasGrabbed = false;

    private float originalLinearDrag;
    private float originalAngularDrag;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Ensure the body type is Dynamic so it can be moved by other physics objects
        rb.bodyType = RigidbodyType2D.Dynamic;

        // Store the original drag values to restore them later
        // 'drag' is used here to represent linear drag for compatibility
        originalLinearDrag = rb.linearDamping;
        originalAngularDrag = rb.angularDamping;

        // Apply high drag to simulate friction/resistance in zero gravity
        rb.linearDamping = temporaryLinearDrag;
        rb.angularDamping = temporaryAngularDrag;

        // Disable gravity initially
        rb.gravityScale = 0f;
    }

    private void Update()
    {
        if (isWaitingForFirstGrab)
        {
            // If the item gets parented, it has been grabbed
            if (transform.parent != null)
            {
                // Restore original drag values so it moves normally when carried
                rb.linearDamping = originalLinearDrag;
                rb.angularDamping = originalAngularDrag;

                wasGrabbed = true;
                isWaitingForFirstGrab = false;
            }
        }
        else if (wasGrabbed)
        {
            // If the parent becomes null again, it has been released/dropped
            if (transform.parent == null)
            {
                // Restore gravity so the object falls
                rb.gravityScale = droppedGravityScale;
                wasGrabbed = false;

                // Self-destruct this component since its job is complete
                Destroy(this);
            }
        }
    }
}