using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Required for detecting level changes

public class CigaretteManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private GameObject lightObject;

    [Tooltip("This reference will be automatically searched for and reassigned using the tag 'CigaretteUI' when a level loads.")]
    [SerializeField] private Image cigaretteUI;

    [Header("Smoke Settings")]
    [Tooltip("Can the player walk while smoking? If false, moving will automatically stop the smoke.")]
    [SerializeField] private bool allowSmokeWalking = true;
    [SerializeField] private float maxCigaretteTime = 60f;

    [Header("UI Sprites")]
    [Tooltip("Drag sprites here: Element 0 = Full Cigarette, Last Element = Tiny Stub")]
    [SerializeField] private Sprite[] cigaretteSprites;

    [Header("Flicker Settings (Starting / Full)")]
    [SerializeField] private float startMinIntensity = 0.5f;
    [SerializeField] private float startMaxIntensity = 2.0f;
    [SerializeField] private float startOuterRadius = 2.0f;
    [SerializeField] private float flickerSpeed = 10f;

    [Header("Flicker Settings (Ending / Stub)")]
    [SerializeField] private float endMinIntensity = 0.1f;
    [SerializeField] private float endMaxIntensity = 0.4f;
    [SerializeField] private float endOuterRadius = 0.5f;

    private Light2D cigaretteLight;
    private float currentCigaretteTime;
    private bool isSmokingActive;

    private void OnEnable()
    {
        // Subscribe to Unity's scene loaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Unsubscribe to clean up memory
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        currentCigaretteTime = maxCigaretteTime;

        if (lightObject != null)
        {
            cigaretteLight = lightObject.GetComponent<Light2D>();

            if (cigaretteLight == null)
            {
                Debug.LogError("CigaretteManager: The assigned lightObject is missing a 'Light 2D' component.");
            }

            lightObject.SetActive(false);
        }

        // Subscribe to press and release events
        if (inputBroker != null)
        {
            inputBroker.OnSmokePressed += StartSmoking;
            inputBroker.OnSmokeReleased += StopSmoking;
        }
        else
        {
            Debug.LogError("CigaretteManager: PlayerInputBroker reference is missing.");
        }

        // Perform the initial search at startup
        FindCigaretteUI();
    }

    private void OnDestroy()
    {
        // Unsubscribe to clean up references
        if (inputBroker != null)
        {
            inputBroker.OnSmokePressed -= StartSmoking;
            inputBroker.OnSmokeReleased -= StopSmoking;
        }
    }

    // Corrected the second parameter type to LoadSceneMode
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Re-find the UI whenever a new level/scene finishes loading
        FindCigaretteUI();
    }

    private void FindCigaretteUI()
    {
        GameObject uiObj = GameObject.FindWithTag("CigaretteUI");
        if (uiObj != null)
        {
            cigaretteUI = uiObj.GetComponent<Image>();

            // Instantly update the newly found UI to display the current cigarette progress
            float lifeRatio = currentCigaretteTime / maxCigaretteTime;
            UpdateUISprite(lifeRatio);
        }
        else
        {
            Debug.LogWarning("CigaretteManager: Could not find any UI Image tagged 'CigaretteUI' in this level.");
        }
    }

    private void Update()
    {
        if (!isSmokingActive) return;

        // Cancel smoking if movement is detected and walk-smoking is disallowed
        if (!allowSmokeWalking && IsPlayerMoving())
        {
            StopSmoking();
            return;
        }

        if (currentCigaretteTime > 0)
        {
            BurnCigarette();
        }
        else
        {
            StopSmoking();
        }
    }

    private void StartSmoking()
    {
        // Do not allow smoking if the cigarette is completely burned out
        if (currentCigaretteTime <= 0) return;

        isSmokingActive = true;

        if (lightObject != null)
        {
            lightObject.SetActive(true);
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsSmoking", true);
        }
    }

    private void StopSmoking()
    {
        // Guard clause to prevent redundant operations
        if (!isSmokingActive) return;

        isSmokingActive = false;

        if (lightObject != null)
        {
            lightObject.SetActive(false);
        }

        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsSmoking", false);
        }
    }

    private void BurnCigarette()
    {
        currentCigaretteTime -= Time.deltaTime;
        currentCigaretteTime = Mathf.Max(0, currentCigaretteTime);

        float lifeRatio = currentCigaretteTime / maxCigaretteTime;

        UpdateUISprite(lifeRatio);
        UpdateLight(lifeRatio);
    }

    private void UpdateUISprite(float ratio)
    {
        if (cigaretteSprites.Length == 0 || cigaretteUI == null) return;

        float invertedRatio = 1f - ratio;
        int index = Mathf.FloorToInt(invertedRatio * cigaretteSprites.Length);
        index = Mathf.Clamp(index, 0, cigaretteSprites.Length - 1);

        cigaretteUI.sprite = cigaretteSprites[index];
    }

    private void UpdateLight(float ratio)
    {
        if (cigaretteLight == null) return;

        float currentMin = Mathf.Lerp(endMinIntensity, startMinIntensity, ratio);
        float currentMax = Mathf.Lerp(endMaxIntensity, startMaxIntensity, ratio);

        cigaretteLight.pointLightOuterRadius = Mathf.Lerp(endOuterRadius, startOuterRadius, ratio);

        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        cigaretteLight.intensity = Mathf.Lerp(currentMin, currentMax, noise);
    }

    private bool IsPlayerMoving()
    {
        return inputBroker != null && inputBroker.MoveInput.sqrMagnitude > 0.01f;
    }
}