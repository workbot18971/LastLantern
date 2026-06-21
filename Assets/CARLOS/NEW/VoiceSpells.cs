using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;

public class VoiceSpells : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputBroker inputBroker;

    [Header("Spell 1: Light")]
    [SerializeField] private string lightPhrase = "let there be light";
    [SerializeField] private Light2D globalLight;
    [SerializeField] private float lightDuration = 5f;

    [Header("Spell 2: Spawner")]
    [SerializeField] private string spawnPhrase = "arise kevin";
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private Transform spawnLocation;

    [Header("Spell 3: Invisibility")]
    [SerializeField] private string invisPhrase = "vanish";
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private float invisDuration = 5f;
    [SerializeField][Range(0f, 1f)] private float invisibleAlpha = 0.3f;

    private KeywordRecognizer keywordRecognizer;
    private Coroutine lightCoroutine;
    private Coroutine invisCoroutine;
    private Dictionary<string, System.Action> spellDictionary;
    private bool isListeningForSpells = false;

    void Start()
    {
        // Fallback search if the reference is not assigned in the inspector
        if (inputBroker == null)
        {
            inputBroker = FindAnyObjectByType<PlayerInputBroker>();
        }

        if (inputBroker != null)
        {
            inputBroker.OnCastPressed += StartListening;
            inputBroker.OnCastReleased += StopListening;
        }
        else
        {
            Debug.LogError("VoiceSpells: PlayerInputBroker is missing in the scene!");
        }

        spellDictionary = new Dictionary<string, System.Action>();
        List<string> activeKeywords = new List<string>();

        if (SpellData.HasLightCommand)
        {
            activeKeywords.Add(lightPhrase);
            spellDictionary.Add(lightPhrase, LetThereBeLight);
        }

        if (SpellData.HasSpawnCommand)
        {
            activeKeywords.Add(spawnPhrase);
            spellDictionary.Add(spawnPhrase, SpawnPrefab);
        }

        if (SpellData.HasInvisCommand)
        {
            activeKeywords.Add(invisPhrase);
            spellDictionary.Add(invisPhrase, TriggerInvisibility);
        }

        // Initialize the recognizer, but DO NOT START IT YET
        if (activeKeywords.Count > 0)
        {
            keywordRecognizer = new KeywordRecognizer(activeKeywords.ToArray());
            keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
            Debug.Log($"Spell Manager ready. Hold the Cast button to cast {activeKeywords.Count} spells.");
        }
    }

    private void StartListening()
    {
        if (keywordRecognizer == null || isListeningForSpells) return;

        isListeningForSpells = true;

        // 1. Tell the MicManager to shut down temporarily
        if (MicManager.Instance != null) MicManager.Instance.PauseMicForSpeechRecognition();

        // 2. Turn on Windows Speech Recognition
        keywordRecognizer.Start();
        Debug.Log("Listening for spells...");
    }

    private void StopListening()
    {
        if (keywordRecognizer == null || !isListeningForSpells) return;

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

    // --- SPELL 1 LOGIC ---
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

    // --- SPELL 2 LOGIC ---
    private void SpawnPrefab()
    {
        if (prefabToSpawn != null)
        {
            Vector3 pos = spawnLocation != null ? spawnLocation.position : Vector3.zero;
            Instantiate(prefabToSpawn, pos, Quaternion.identity);
        }
    }

    // --- SPELL 3 LOGIC ---
    private void TriggerInvisibility()
    {
        if (playerSprite != null)
        {
            // Stop existing routine if they cast it while already invisible
            if (invisCoroutine != null) StopCoroutine(invisCoroutine);
            invisCoroutine = StartCoroutine(InvisibilityRoutine());
        }
        else
        {
            Debug.LogWarning("Invisibility failed: No Player SpriteRenderer assigned in the inspector!");
        }
    }

    private IEnumerator InvisibilityRoutine()
    {
        Color originalColor = playerSprite.color;
        Color invisColor = originalColor;
        invisColor.a = invisibleAlpha;

        playerSprite.color = invisColor;

        yield return new WaitForSeconds(invisDuration);

        playerSprite.color = originalColor;
    }

    void OnDestroy()
    {
        // Unsubscribe from input events
        if (inputBroker != null)
        {
            inputBroker.OnCastPressed -= StartListening;
            inputBroker.OnCastReleased -= StopListening;
        }

        if (keywordRecognizer != null)
        {
            if (keywordRecognizer.IsRunning) keywordRecognizer.Stop();
            keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
            keywordRecognizer.Dispose();
        }
    }
}