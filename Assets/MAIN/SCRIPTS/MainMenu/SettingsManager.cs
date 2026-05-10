using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering; // Required for Post-Processing volume control

public class SettingsManager : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle goreToggle;
    [SerializeField] private Toggle grainToggle;

    [Header("External References")]
    [Tooltip("Drag the Global Volume object here (the one with Film Grain)")]
    [SerializeField] private GameObject postProcessVolume;

    [Header("Global Settings")]
    public static bool IsGoreEnabled = true;

    private void Start()
    {
        // Sync UI to current game state
        volumeSlider.value = AudioListener.volume;
        fullscreenToggle.isOn = Screen.fullScreen;
        qualityDropdown.value = QualitySettings.GetQualityLevel();
        goreToggle.isOn = IsGoreEnabled;

        if (postProcessVolume != null)
            grainToggle.isOn = postProcessVolume.activeSelf;
    }

    public void SetVolume(float volume) => AudioListener.volume = volume;

    public void SetQuality(int qualityIndex) => QualitySettings.SetQualityLevel(qualityIndex);

    public void SetFullscreen(bool isFullscreen) => Screen.fullScreen = isFullscreen;

    public void SetGore(bool isEnabled)
    {
        IsGoreEnabled = isEnabled;
        Debug.Log("Gore: " + (IsGoreEnabled ? "ON" : "OFF"));
    }

    // New: Toggles the object holding your Film Grain effect
    public void SetFilmGrain(bool isEnabled)
    {
        if (postProcessVolume != null)
        {
            postProcessVolume.SetActive(isEnabled);
            Debug.Log("Film Grain: " + isEnabled);
        }
    }
}