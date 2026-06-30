using UnityEngine;

[RequireComponent(typeof(PlayerInputBroker))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerSuicideEmote : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource audioSource;

    [Header("Audio Settings")]
    [Tooltip("The sound effect of the gunshot.")]
    [SerializeField] private AudioClip gunshotSound;
    [Range(0f, 1f)][SerializeField] private float soundVolume = 1f;

    [Header("Animation Settings")]
    [Tooltip("The boolean animator parameter set to true while holding the button.")]
    [SerializeField] private string suicideActiveBool = "IsSuicideEmote";

    private bool isPreparingSuicide = false;

    private void Awake()
    {
        if (inputBroker == null) inputBroker = GetComponent<PlayerInputBroker>();
        if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnSuicidePressed += StartSuicidePrep;
            inputBroker.OnSuicideReleased += ExecuteSuicide;
        }
    }

    private void OnDisable()
    {
        if (inputBroker != null)
        {
            inputBroker.OnSuicidePressed -= StartSuicidePrep;
            inputBroker.OnSuicideReleased -= ExecuteSuicide;
        }
    }

    private void StartSuicidePrep()
    {
        // Don't trigger if the player is already dead
        if (playerHealth != null && playerHealth.IsDead) return;

        isPreparingSuicide = true;

        // Turn on the preparation animation (holding gun to head, etc.)
        if (animator != null)
        {
            animator.SetBool(suicideActiveBool, true);
        }
    }

    private void ExecuteSuicide()
    {
        // Only run if the player was actively holding down the key
        if (!isPreparingSuicide) return;
        isPreparingSuicide = false;

        // Reset the animation state
        if (animator != null)
        {
            animator.SetBool(suicideActiveBool, false);
        }

        // Double check they didn't die from something else during the prep
        if (playerHealth != null && playerHealth.IsDead) return;

        // Play the gunshot audio
        if (audioSource != null && gunshotSound != null)
        {
            audioSource.PlayOneShot(gunshotSound, soundVolume);
        }
        else if (gunshotSound != null)
        {
            // Fallback play-at-point if no AudioSource is configured
            AudioSource.PlayClipAtPoint(gunshotSound, transform.position, soundVolume);
        }

        // Kill the player
        if (playerHealth != null)
        {
            playerHealth.Die(DeathType.StandardGib);
        }
    }
}