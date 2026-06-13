using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem;

public class KevinListener : MonoBehaviour
{
    [Header("Spell 1: Light")]
    [SerializeField] private string lightPhrase = "let there be light";
    [SerializeField] private Light2D globalLight;
    [SerializeField] private float lightDuration = 5f;

    [Header("Spell 2: Spawner")]
    [SerializeField] private string spawnPhrase = "arise kevin";
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private Transform spawnLocation;

    [Header("Input Settings")]
    [Tooltip("The key the player must HOLD down to speak a spell.")]
    [SerializeField] private Key spellKey = Key.LeftAlt;

    private KeywordRecognizer keywordRecognizer;
    private Coroutine lightCoroutine;
    private Dictionary<string, System.Action> spellDictionary;
    private bool isListeningForSpells = false;

    void Start()
    {
        spellDictionary = new Dictionary<string, System.Action>();
        List<string> activeKeywords = new List<string>();

        if (PlayerPrefs.GetInt("HasLightCommand", 0) == 1)
        {
            activeKeywords.Add(lightPhrase);
            spellDictionary.Add(lightPhrase, LetThereBeLight);
        }

        if (PlayerPrefs.GetInt("HasSpawnCommand", 0) == 1)
        {
            activeKeywords.Add(spawnPhrase);
            spellDictionary.Add(spawnPhrase, SpawnPrefab);
        }

        // Initialize the recognizer, but DO NOT START IT YET
        if (activeKeywords.Count > 0)
        {
            keywordRecognizer = new KeywordRecognizer(activeKeywords.ToArray());
            keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
            Debug.Log($"Spell Manager ready. Hold {spellKey} to cast {activeKeywords.Count} spells.");
        }
    }

    void Update()
    {
        if (keywordRecognizer == null || Keyboard.current == null) return;

        // When the key is PRESSED down
        if (Keyboard.current[spellKey].wasPressedThisFrame && !isListeningForSpells)
        {
            StartListening();
        }

        // When the key is RELEASED
        if (Keyboard.current[spellKey].wasReleasedThisFrame && isListeningForSpells)
        {
            StopListening();
        }
    }

    private void StartListening()
    {
        isListeningForSpells = true;

        // 1. Tell the MicManager to shut down temporarily
        if (MicManager.Instance != null) MicManager.Instance.PauseMicForSpeechRecognition();

        // 2. Turn on Windows Speech Recognition
        keywordRecognizer.Start();
        Debug.Log("Listening for spells...");
    }

    private void StopListening()
    {
        isListeningForSpells = false;

        // 1. Turn off Windows Speech Recognition
        if (keywordRecognizer.IsRunning) keywordRecognizer.Stop();

        // 2. Tell the MicManager it is safe to turn back on
        if (MicManager.Instance != null) MicManager.Instance.ResumeMicAfterSpeechRecognition();

        Debug.Log("Spell listening stopped.");
    }

    private void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        string spokenWords = args.text;
        if (spellDictionary.ContainsKey(spokenWords))
        {
            Debug.Log($"Spell cast: {spokenWords}");
            spellDictionary[spokenWords].Invoke();

            // Optional: Auto-stop listening after a successful spell cast
            StopListening();
        }
    }

    private void LetThereBeLight()
    {
        if (globalLight != null)
        {
            if (lightCoroutine != null) StopCoroutine(lightCoroutine);
            lightCoroutine = StartCoroutine(LightFlashRoutine());
        }
    }

    private IEnumerator LightFlashRoutine()
    {
        float originalIntensity = globalLight.intensity;
        globalLight.intensity = 1f;
        yield return new WaitForSeconds(lightDuration);
        globalLight.intensity = originalIntensity;
    }

    private void SpawnPrefab()
    {
        if (prefabToSpawn != null)
        {
            Vector3 pos = spawnLocation != null ? spawnLocation.position : Vector3.zero;
            Instantiate(prefabToSpawn, pos, Quaternion.identity);
        }
    }

    void OnDestroy()
    {
        if (keywordRecognizer != null)
        {
            if (keywordRecognizer.IsRunning) keywordRecognizer.Stop();
            keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
            keywordRecognizer.Dispose();
        }
    }
}