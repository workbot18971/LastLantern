using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    [Header("Settings")]
    public string sceneToLoad = "GameScene";
    public float minWaitTime = 8.0f;
    public string menuMusicName = "MenuTheme";

    [Header("Loading Screens")]
    [Tooltip("Drag your 3 loading screen GameObjects here from the Canvas.")]
    public GameObject[] loadingScreens;

    [Header("Next Button UI")]
    public GameObject nextButtonObject;
    public Image imageToFlash;
    public float fadeInSpeed = 0.8f;    // Speed of the initial appearance
    public float pulseSpeed = 3.0f;     // Speed of the gentle pulsing
    public float pulseIntensity = 0.3f; // How much it dims (0.1 = subtle, 0.9 = nearly invisible)

    private AsyncOperation operation;
    private bool canProceed = false;

    void Start()
    {
        // --- RANDOM LOADING SCREEN LOGIC ---
        if (loadingScreens != null && loadingScreens.Length > 0)
        {
            // Pick a random number between 0 and the number of screens in the array
            int randomIndex = Random.Range(0, loadingScreens.Length);

            // Loop through the array: turn ON the chosen one, turn OFF the others
            for (int i = 0; i < loadingScreens.Length; i++)
            {
                if (loadingScreens[i] != null)
                {
                    loadingScreens[i].SetActive(i == randomIndex);
                }
            }
        }
        // -----------------------------------

        if (nextButtonObject != null)
            nextButtonObject.SetActive(false);

        SetImageAlpha(0);

        if (AudioManager.instance != null)
            AudioManager.instance.PlayMusic(menuMusicName);

        StartCoroutine(LoadProcess());
    }

    IEnumerator LoadProcess()
    {
        float startTime = Time.time;
        operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
            yield return null;

        float timeElapsed = Time.time - startTime;
        if (timeElapsed < minWaitTime)
            yield return new WaitForSeconds(minWaitTime - timeElapsed);

        ShowNextButton();
    }

    void ShowNextButton()
    {
        if (nextButtonObject != null)
        {
            nextButtonObject.SetActive(true);
            canProceed = true;
            StartCoroutine(SmoothEntranceRoutine());
        }
    }

    IEnumerator SmoothEntranceRoutine()
    {
        if (imageToFlash == null) yield break;

        float currentAlpha = 0f;

        // PHASE 1: Gentle Fade In
        while (currentAlpha < 1.0f)
        {
            currentAlpha += Time.deltaTime * fadeInSpeed;
            SetImageAlpha(Mathf.Clamp01(currentAlpha));
            yield return null;
        }

        // PHASE 2: Gentle "Breath" Pulse
        // We start the sine wave at a point where it equals 1.0 so there is NO jump.
        float sineOffset = Mathf.PI / 2;

        while (canProceed)
        {
            // This formula ensures the pulse starts at 1.0 and dips down, then back to 1.0
            float lerpVal = (Mathf.Sin(Time.time * pulseSpeed + sineOffset) + 1) / 2;
            float pulseAlpha = Mathf.Lerp(1.0f - pulseIntensity, 1.0f, lerpVal);

            SetImageAlpha(pulseAlpha);
            yield return null;
        }
    }

    private void SetImageAlpha(float alpha)
    {
        if (imageToFlash != null)
        {
            Color c = imageToFlash.color;
            c.a = alpha;
            imageToFlash.color = c;
        }
    }

    public void ActivateScene()
    {
        if (canProceed)
            operation.allowSceneActivation = true;
    }
}