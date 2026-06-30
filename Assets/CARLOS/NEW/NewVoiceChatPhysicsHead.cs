using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NewVoiceChatPhysicsHead : MonoBehaviour
{
    [Header("Mic Settings")]
    public float sensitivity = 100f;
    public float threshold = 0.01f;

    [Header("Spring Settings")]
    [Tooltip("How snappy the mouth opens and closes. Higher = faster.")]
    public float stiffness = 300f;
    [Tooltip("How much the bounce is resisted. Lower = more bouncy, Higher = stops faster.")]
    public float damping = 15f;
    [Tooltip("The maximum angle the mouth will rotate when loud.")]
    public float maxOpenAngle = 45f;

    private Rigidbody2D headRb;

    // Spring math variables
    private float initialLocalRotation;
    private float currentAngle = 0f;
    private float angularVelocity = 0f;
    private float targetAngle = 0f;

    // Anti-Separation variable
    private Vector3 lockedLocalPosition;

    void Start()
    {
        headRb = GetComponent<Rigidbody2D>();

        // 1. Force the Rigidbody to Kinematic so gravity and external bumps don't break it
        headRb.bodyType = RigidbodyType2D.Kinematic;

        // 2. Store the resting local rotation so we have a baseline to bounce from
        initialLocalRotation = transform.localEulerAngles.z;

        // 3. Store the exact starting position relative to the parent (the body)
        lockedLocalPosition = transform.localPosition;
    }

    void Update()
    {
        if (MicManager.Instance == null) return;

        // Pull the global volume from the Manager
        float currentLoudness = MicManager.Instance.CurrentVolume * sensitivity;

        if (currentLoudness > threshold)
        {
            // Map the loudness to an angle (clamped so it doesn't spin in circles)
            float normalizedLoudness = Mathf.Clamp01(currentLoudness);
            targetAngle = normalizedLoudness * maxOpenAngle;
        }
        else
        {
            // Return to closed state
            targetAngle = 0f;
        }
    }

    void FixedUpdate()
    {
        // Custom Spring Math (Hooke's Law: F = -kx - cv)

        // 1. How far are we from our target?
        float displacement = targetAngle - currentAngle;

        // 2. Calculate the spring force pulling us to the target
        float springForce = displacement * stiffness;

        // 3. Calculate the damping force slowing down the bounce
        float dampingForce = angularVelocity * damping;

        // 4. Calculate total acceleration
        float acceleration = springForce - dampingForce;

        // 5. Apply acceleration to velocity, and velocity to our current angle
        angularVelocity += acceleration * Time.fixedDeltaTime;
        currentAngle += angularVelocity * Time.fixedDeltaTime;

        // 6. Apply local rotation directly to the transform.
        // Because local space is mirrored when the parent scale is negative,
        // we no longer need 'scaleSign'—Unity handles the direction flip automatically.
        float targetLocalZ = initialLocalRotation + currentAngle;
        transform.localRotation = Quaternion.Euler(0, 0, targetLocalZ);
    }

    void LateUpdate()
    {
        // 7. Force the head to stay perfectly locked to its starting coordinates
        transform.localPosition = lockedLocalPosition;
    }
}