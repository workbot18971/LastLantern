using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections;
using UnityEngine.Rendering.Universal; // CRITICAL: Required for 2D Lights in URP

public class KevinListener : MonoBehaviour
{
    [Header("Speech Settings")]
    [Tooltip("The phrase the script will listen for.")]
    [SerializeField] private string targetPhrase = "kevin is gay";

    [Tooltip("The message that will print to the Unity Console.")]
    [SerializeField] private string debugLogMessage = "grow mustauche";

    [Header("Spawning Settings")]
    [Tooltip("Drag the prefab you want to spawn here.")]
    [SerializeField] private GameObject prefabToSpawn;

    [Tooltip("Drag a Transform/GameObject here to mark the spawn point. If left empty, it spawns at (0, 0, 0).")]
    [SerializeField] private Transform spawnLocation;

    [Header("Global Light Settings")]
    [Tooltip("Drag your Global Light 2D here.")]
    [SerializeField] private Light2D globalLight; // Changed from Light to Light2D

    [Tooltip("How long (in seconds) the light should stay at intensity 1 before changing back.")]
    [SerializeField] private float lightDuration = 5f;

    [Header("Player Settings")]
    [Tooltip("Drag your Player GameObject here so the script can kill them. If left empty, it will try to find it automatically.")]
    [SerializeField] private PlayerController2D player;

    private KeywordRecognizer keywordRecognizer;
    private Coroutine lightCoroutine;

    void Start()
    {
        if (string.IsNullOrEmpty(targetPhrase))
        {
            Debug.LogError("Target Phrase is empty! Please set it in the Inspector.");
            return;
        }

        if (player == null)
        {
            player = FindAnyObjectByType<PlayerController2D>();
        }

        // Initialize the recognizer using the phrase from the inspector
        string[] keywords = new string[] { targetPhrase };
        keywordRecognizer = new KeywordRecognizer(keywords);

        keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
        keywordRecognizer.Start();

        Debug.Log($"Speech listener started. Listening for: \"{targetPhrase}\"");
    }

    private void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        if (args.text == targetPhrase)
        {
            Debug.Log(debugLogMessage);

            SpawnPrefab();

            // TriggerPlayerDeath(); // STILL COMMENTED OUT

            LetThereBeLight();
        }
    }

    private void LetThereBeLight()
    {
        if (globalLight != null)
        {
            if (lightCoroutine != null)
            {
                StopCoroutine(lightCoroutine);
            }

            lightCoroutine = StartCoroutine(LightFlashRoutine());
        }
        else
        {
            Debug.LogWarning("LetThereBeLight was called, but no Global Light 2D is assigned in the Inspector!");
        }
    }

    private IEnumerator LightFlashRoutine()
    {
        Debug.Log("Letting there be light...");

        // 1. Save whatever the intensity was right before the phrase was spoken
        float originalIntensity = globalLight.intensity;

        // 2. Set the 2D light intensity to 1
        globalLight.intensity = 1f;

        // 3. Wait for the exact amount of seconds you set in the Inspector
        yield return new WaitForSeconds(lightDuration);

        // 4. Return the light to its original state
        globalLight.intensity = originalIntensity;

        Debug.Log("Light returned to normal.");
    }

    private void SpawnPrefab()
    {
        if (prefabToSpawn != null)
        {
            Vector3 position = spawnLocation != null ? spawnLocation.position : Vector3.zero;
            Quaternion rotation = spawnLocation != null ? spawnLocation.rotation : Quaternion.identity;
            Instantiate(prefabToSpawn, position, rotation);
        }
        else
        {
            Debug.LogWarning("Prefab to Spawn is unassigned in the Inspector! Cannot spawn object.");
        }
    }

    private void TriggerPlayerDeath()
    {
        if (player != null)
        {
            player.TriggerDeath();
        }
        else
        {
            Debug.LogWarning("Player Controller not found! Cannot kill the player.");
        }
    }

    void OnDestroy()
    {
        if (keywordRecognizer != null)
        {
            keywordRecognizer.Stop();
            keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
            keywordRecognizer.Dispose();
        }
    }
}