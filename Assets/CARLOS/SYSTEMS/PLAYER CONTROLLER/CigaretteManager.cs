using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI; // Required for UI Elements

public class CigaretteManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private GameObject lightObject;
    [SerializeField] private Image cigaretteUI; // The UI Image on your canvas

    [Header("Emote & Timer Settings")]
    [SerializeField] private string emoteStateName = "Emote2";
    [SerializeField] private string smokingWalkStateName = "SMOKINGWALK"; // ⬅️ Added this to track the walking animation
    [SerializeField] private float maxCigaretteTime = 60f; // Total seconds the cigarette lasts

    [Header("UI Sprites")]
    [Tooltip("Drag sprites here in order: Element 0 = Full Cigarette, Last Element = Tiny Stub")]
    [SerializeField] private Sprite[] cigaretteSprites;

    [Header("Flicker Settings (Starting / Full)")]
    [SerializeField] private float startMinIntensity = 0.5f;
    [SerializeField] private float startMaxIntensity = 2.0f;
    [SerializeField] private float startOuterRadius = 2.0f; // Optional: Makes the light physically larger
    [SerializeField] private float flickerSpeed = 10f;

    [Header("Flicker Settings (Ending / Stub)")]
    [SerializeField] private float endMinIntensity = 0.1f;
    [SerializeField] private float endMaxIntensity = 0.4f;
    [SerializeField] private float endOuterRadius = 0.5f;   // Optional: Makes the light shrink

    private Light2D cigaretteLight;
    private float currentCigaretteTime;

    void Start()
    {
        // Set the timer to full at the start
        currentCigaretteTime = maxCigaretteTime;

        if (lightObject != null)
        {
            cigaretteLight = lightObject.GetComponent<Light2D>();

            if (cigaretteLight == null)
            {
                Debug.LogError("Error: You assigned the Light Object, but it doesn't have a 'Light 2D' component on it!");
            }

            lightObject.SetActive(false);
        }
    }

    void Update()
    {
        if (playerAnimator == null || lightObject == null) return;

        // ⬅️ Updated to return true if EITHER the idle smoke OR the walk smoke is playing
        AnimatorStateInfo stateInfo = playerAnimator.GetCurrentAnimatorStateInfo(0);
        bool isPlayingEmote = stateInfo.IsName(emoteStateName) || stateInfo.IsName(smokingWalkStateName);

        // Only burn the cigarette if a smoking animation is playing AND we still have time left
        if (isPlayingEmote && currentCigaretteTime > 0)
        {
            if (!lightObject.activeSelf) lightObject.SetActive(true);

            // 1. Drain the timer
            currentCigaretteTime -= Time.deltaTime;
            currentCigaretteTime = Mathf.Max(0, currentCigaretteTime); // Prevent going below zero

            // 2. Calculate the life ratio (1.0 = full, 0.0 = empty)
            float lifeRatio = currentCigaretteTime / maxCigaretteTime;

            // 3. Update the visual features
            UpdateUISprite(lifeRatio);
            UpdateLight(lifeRatio);
        }
        else
        {
            // Turn off the light if we stop the emote OR the cigarette burns out completely
            if (lightObject.activeSelf) lightObject.SetActive(false);
        }
    }

    private void UpdateUISprite(float ratio)
    {
        if (cigaretteSprites.Length == 0 || cigaretteUI == null) return;

        // Invert the ratio because Element 0 is the FULL cigarette.
        // As the ratio drops to 0, invertedRatio goes to 1.
        float invertedRatio = 1f - ratio;

        // Map the inverted ratio to an array index
        int index = Mathf.FloorToInt(invertedRatio * cigaretteSprites.Length);

        // Clamp it to make sure we don't accidentally ask for an index outside the array
        index = Mathf.Clamp(index, 0, cigaretteSprites.Length - 1);

        cigaretteUI.sprite = cigaretteSprites[index];
    }

    private void UpdateLight(float ratio)
    {
        if (cigaretteLight == null) return;

        // Interpolate (Lerp) between the ending values and starting values based on the life ratio
        float currentMin = Mathf.Lerp(endMinIntensity, startMinIntensity, ratio);
        float currentMax = Mathf.Lerp(endMaxIntensity, startMaxIntensity, ratio);

        // Shrink the physical size of the light as it burns
        cigaretteLight.pointLightOuterRadius = Mathf.Lerp(endOuterRadius, startOuterRadius, ratio);

        // Apply the flicker using the dynamically weakening min/max intensities
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        cigaretteLight.intensity = Mathf.Lerp(currentMin, currentMax, noise);
    }
}