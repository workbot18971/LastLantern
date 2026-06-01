using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Wheelchair controller with an exertion-to-death system.
///
/// The more the player wheels around, the higher their exertion climbs.
/// A periodic sound plays at increasing pitch as tension builds — the interval
/// between sounds shrinks as exertion rises. When the bar fills, a death sound
/// plays, then the death animation fires and all movement is locked out.
/// </summary>
public class SimpleCarDrive : MonoBehaviour
{
    // -----------------------------------------------------------------------
    //  HINGE JOINTS & MOTOR
    // -----------------------------------------------------------------------

    [Header("Hinge Joints")]
    public HingeJoint2D backWheel;
    public HingeJoint2D frontWheel;

    [Header("Motor Settings")]
    public float speed = 1500f;
    public float torque = 1000f;

    // -----------------------------------------------------------------------
    //  EXERTION
    // -----------------------------------------------------------------------

    [Header("Exertion")]
    [Tooltip("Total exertion the player can accumulate before death.")]
    [SerializeField] private float maxExertion = 100f;

    [Tooltip("How fast exertion builds per second while the wheels are spinning.")]
    [SerializeField] private float exertionRate = 4f;

    [Tooltip("How fast exertion drains per second while stationary. Set 0 for no recovery.")]
    [SerializeField] private float exertionDecayRate = 0f;

    // -----------------------------------------------------------------------
    //  PERIODIC TENSION SOUND
    // -----------------------------------------------------------------------

    [Header("Tension Sound")]
    [Tooltip("Sound that plays periodically as exertion climbs (e.g. laboured breathing, heartbeat).")]
    [SerializeField] private AudioClip tensionClip;

    [Tooltip("Pitch of the very first tension sound play.")]
    [SerializeField] private float startPitch = 0.8f;

    [Tooltip("How much pitch increases every time the tension sound plays.")]
    [SerializeField] private float pitchIncrement = 0.18f;

    [Tooltip("Seconds between tension sounds at zero exertion.")]
    [SerializeField] private float baseSoundInterval = 5f;

    [Tooltip("Seconds between tension sounds at maximum exertion (interval shrinks as tension rises).")]
    [SerializeField] private float minSoundInterval = 0.8f;

    // -----------------------------------------------------------------------
    //  DEATH
    // -----------------------------------------------------------------------

    [Header("Death")]
    [Tooltip("Sound that plays once right before the death animation triggers.")]
    [SerializeField] private AudioClip deathClip;

    [Tooltip("How long to wait after the death sound before firing the death animation trigger.")]
    [SerializeField] private float deathAnimDelay = 0.5f;

    [Tooltip("Animator on the player (or a child). Leave empty to skip the animation.")]
    [SerializeField] private Animator animator;

    [Tooltip("Exact name of the Animator trigger parameter that starts the death animation.")]
    [SerializeField] private string deathAnimTrigger = "Die";

    [Tooltip("Optional: GameObject or component to disable when the player dies (e.g. a UI health bar).")]
    [SerializeField] private GameObject deactivateOnDeath;

    // -----------------------------------------------------------------------
    //  AUDIO SOURCE
    // -----------------------------------------------------------------------

    [Header("Audio")]
    [Tooltip("AudioSource used for all sounds. One is grabbed from this GameObject if left empty.")]
    [SerializeField] private AudioSource audioSource;

    // -----------------------------------------------------------------------
    //  PRIVATE STATE
    // -----------------------------------------------------------------------

    private InputAction moveAction;
    private float moveInput;

    private float currentExertion = 0f;
    private float currentPitch;
    private float soundTimer = 0f;
    private bool isDying = false;

    // -----------------------------------------------------------------------
    //  UNITY LIFECYCLE
    // -----------------------------------------------------------------------

    private void Start()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        if (moveAction != null) moveAction.Enable();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            Debug.LogWarning("[SimpleCarDrive] No AudioSource found — sounds won't play.");

        currentPitch = startPitch;

        // Start the timer partway through so the first sound isn't instant.
        soundTimer = baseSoundInterval * 0.5f;
    }

    private void Update()
    {
        if (isDying) return;

        // Read input.
        if (moveAction != null)
            moveInput = moveAction.ReadValue<Vector2>().x;

        UpdateExertion();
        UpdateTensionSound();
    }

    private void FixedUpdate()
    {
        if (isDying) return;

        ApplyMotor(backWheel);
        ApplyMotor(frontWheel);
    }

    // -----------------------------------------------------------------------
    //  EXERTION
    // -----------------------------------------------------------------------

    private void UpdateExertion()
    {
        bool isMoving = Mathf.Abs(moveInput) > 0.1f;

        if (isMoving)
        {
            currentExertion += exertionRate * Time.deltaTime;

            if (currentExertion >= maxExertion)
            {
                currentExertion = maxExertion;
                StartDeath();
            }
        }
        else if (exertionDecayRate > 0f)
        {
            currentExertion = Mathf.Max(0f, currentExertion - exertionDecayRate * Time.deltaTime);
        }
    }

    // -----------------------------------------------------------------------
    //  TENSION SOUND
    // -----------------------------------------------------------------------

    private void UpdateTensionSound()
    {
        if (tensionClip == null || audioSource == null) return;

        // Interval shrinks linearly from base → min as exertion fills.
        float progress = currentExertion / maxExertion;           // 0 → 1
        float currentInterval = Mathf.Lerp(baseSoundInterval, minSoundInterval, progress);

        soundTimer += Time.deltaTime;

        if (soundTimer >= currentInterval)
        {
            soundTimer = 0f;
            PlayTensionSound();
        }
    }

    private void PlayTensionSound()
    {
        if (audioSource == null || tensionClip == null) return;

        audioSource.pitch = currentPitch;
        audioSource.PlayOneShot(tensionClip);

        currentPitch += pitchIncrement;
    }

    // -----------------------------------------------------------------------
    //  DEATH SEQUENCE
    // -----------------------------------------------------------------------

    private void StartDeath()
    {
        isDying = true;

        // Lock out the wheels immediately.
        StopMotor(backWheel);
        StopMotor(frontWheel);

        if (deactivateOnDeath != null)
            deactivateOnDeath.SetActive(false);

        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        // Play the death sound at the pitch it has reached by now.
        if (audioSource != null && deathClip != null)
        {
            audioSource.pitch = currentPitch;
            audioSource.PlayOneShot(deathClip);
        }

        // Wait before firing the animation so the sound has a beat to land.
        yield return new WaitForSeconds(deathAnimDelay);

        if (animator != null && !string.IsNullOrEmpty(deathAnimTrigger))
            animator.SetTrigger(deathAnimTrigger);

        Debug.Log("[SimpleCarDrive] Player has died from exertion.");
    }

    // -----------------------------------------------------------------------
    //  MOTOR
    // -----------------------------------------------------------------------

    private void ApplyMotor(HingeJoint2D wheel)
    {
        if (wheel == null) return;

        if (Mathf.Abs(moveInput) > 0.1f)
        {
            wheel.useMotor = true;
            JointMotor2D motor = wheel.motor;
            motor.motorSpeed = moveInput * -speed;
            motor.maxMotorTorque = torque;
            wheel.motor = motor;
        }
        else
        {
            wheel.useMotor = false;
        }
    }

    private void StopMotor(HingeJoint2D wheel)
    {
        if (wheel == null) return;
        wheel.useMotor = false;
    }

    // -----------------------------------------------------------------------
    //  PUBLIC UTILITY
    // -----------------------------------------------------------------------

    /// <summary>Returns exertion as a 0–1 value. Useful for driving a UI health bar.</summary>
    public float GetExertionNormalized() => currentExertion / maxExertion;
}