using UnityEngine;

public class PlayerPushGrab : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private Animator animator;

    [Header("Interaction Zone")]
    [Tooltip("The BoxCollider2D (Trigger) on the child GameObject used as the interaction zone.")]
    [SerializeField] private Collider2D interactionTrigger;
    [Tooltip("Assign a layer to your pushable/grabbable physics objects to optimize detection.")]
    [SerializeField] private LayerMask interactableLayer;

    [Header("Grab Settings")]
    [Tooltip("The point on the player where the grabbed object will sit.")]
    [SerializeField] private Transform grabPoint;
    [Tooltip("If true, the object snaps directly to the Grab Point. If false, it stays exactly where it was inside the trigger zone relative to you.")]
    [SerializeField] private bool teleportToGrabPoint = false;

    [Header("Push Settings")]
    [SerializeField] private float pushForce = 5f;

    // Animator Parameter Hashes
    private static readonly int PushTrigger = Animator.StringToHash("Push");
    private static readonly int IsGrabbingBool = Animator.StringToHash("IsGrabbing");

    private Rigidbody2D grabbedObject;
    private RigidbodyType2D originalBodyType;
    private bool isHoldingObject = false;

    private void Start()
    {
        if (inputBroker == null)
        {
            inputBroker = FindAnyObjectByType<PlayerInputBroker>();
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (interactionTrigger == null)
        {
            Debug.LogError("PlayerPushGrab: Please assign the child BoxCollider2D (Trigger) in the inspector!");
        }

        if (inputBroker != null)
        {
            inputBroker.OnPushPressed += TryPush;
            inputBroker.OnGrabPressed += TryGrab;
            inputBroker.OnGrabReleased += ReleaseGrab;
        }
    }

    private void TryPush()
    {
        if (isHoldingObject) return;

        // 1. Play the push animation instantly, even if there is no object in the zone
        if (animator != null)
        {
            animator.SetTrigger(PushTrigger);
        }

        // 2. Check if there is an object to apply physics force to
        Rigidbody2D target = GetClosestTargetInZone();
        if (target != null && target.bodyType == RigidbodyType2D.Dynamic)
        {
            Vector2 pushDir = transform.lossyScale.x > 0f ? Vector2.right : Vector2.left;
            target.AddForce(pushDir * pushForce, ForceMode2D.Impulse);
            Debug.Log($"Pushed: {target.name}");
        }
    }

    private void TryGrab()
    {
        if (isHoldingObject) return;

        // Grab only executes if there is actually a target in the zone
        Rigidbody2D target = GetClosestTargetInZone();
        if (target != null)
        {
            grabbedObject = target;
            originalBodyType = target.bodyType;

            target.bodyType = RigidbodyType2D.Kinematic;
            target.linearVelocity = Vector2.zero;
            target.angularVelocity = 0f;

            target.transform.SetParent(grabPoint, true);

            if (teleportToGrabPoint)
            {
                target.transform.localPosition = Vector3.zero;
            }

            if (animator != null)
            {
                animator.SetBool(IsGrabbingBool, true);
            }

            isHoldingObject = true;
            Debug.Log($"Grabbed: {target.name}");
        }
    }

    private void ReleaseGrab()
    {
        if (!isHoldingObject || grabbedObject == null) return;

        grabbedObject.transform.SetParent(null);
        grabbedObject.bodyType = originalBodyType;

        if (animator != null)
        {
            animator.SetBool(IsGrabbingBool, false);
        }

        Debug.Log($"Released: {grabbedObject.name}");

        grabbedObject = null;
        isHoldingObject = false;
    }

    private Rigidbody2D GetClosestTargetInZone()
    {
        if (interactionTrigger == null) return null;

        ContactFilter2D filter = new ContactFilter2D();
        filter.useLayerMask = true;
        filter.SetLayerMask(interactableLayer);
        filter.useTriggers = false;

        Collider2D[] results = new Collider2D[10];
        int count = interactionTrigger.Overlap(filter, results);

        Rigidbody2D closestRb = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider2D col = results[i];
            if (col == null) continue;

            if (col.transform.IsChildOf(transform)) continue;

            Rigidbody2D rb = col.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float distance = Vector2.Distance(transform.position, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestRb = rb;
                }
            }
        }

        return closestRb;
    }

    private void OnDestroy()
    {
        if (inputBroker != null)
        {
            inputBroker.OnPushPressed -= TryPush;
            inputBroker.OnGrabPressed -= TryGrab;
            inputBroker.OnGrabReleased -= ReleaseGrab;
        }
    }
}