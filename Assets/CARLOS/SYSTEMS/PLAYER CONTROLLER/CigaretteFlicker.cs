using UnityEngine;
using UnityEngine.Rendering.Universal; // ⬅️ Required for 2D Lights

public class CigaretteFlicker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private GameObject lightObject;

    [Header("Emote Settings")]
    [SerializeField] private string emoteStateName = "Emote2";

    [Header("Flicker Settings")]
    [SerializeField] private float minIntensity = 0.5f;
    [SerializeField] private float maxIntensity = 2.0f;
    [SerializeField] private float flickerSpeed = 10f;

    // ⬅️ Changed to Light2D
    private Light2D cigaretteLight;

    void Start()
    {
        if (lightObject != null)
        {
            // ⬅️ Look specifically for the Light2D component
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

        bool isPlayingEmote = playerAnimator.GetCurrentAnimatorStateInfo(0).IsName(emoteStateName);

        if (isPlayingEmote)
        {
            if (!lightObject.activeSelf) lightObject.SetActive(true);

            if (cigaretteLight != null)
            {
                // Create the flicker effect
                float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
                cigaretteLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
            }
        }
        else
        {
            if (lightObject.activeSelf) lightObject.SetActive(false);
        }
    }
}