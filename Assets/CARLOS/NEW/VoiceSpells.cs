using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class VoiceSpells : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputBroker inputBroker;
    [SerializeField] private PlayerInventory playerInventory;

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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        if (inputBroker != null)
        {
            inputBroker.OnCastPressed += StartListening;
            inputBroker.OnCastReleased += StopListening;
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (inputBroker != null)
        {
            inputBroker.OnCastPressed -= StartListening;
            inputBroker.OnCastReleased -= StopListening;
        }
    }

    void Start()
    {
        if (inputBroker == null)
        {
            inputBroker = GetComponentInParent<PlayerInputBroker>();
            if (inputBroker == null)
            {
                inputBroker = FindAnyObjectByType<PlayerInputBroker>();
            }
        }

        EnsureInventoryReference();
        FindSceneSpecificReferences();
        InitializeSpellDictionary();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureInventoryReference();
        FindSceneSpecificReferences();
        InitializeSpellDictionary();
    }

    private void EnsureInventoryReference()
    {
        if (playerInventory == null)
        {
            playerInventory = GetComponentInParent<PlayerInventory>();
            if (playerInventory == null)
            {
                playerInventory = GetComponentInChildren<PlayerInventory>();
            }
        }
    }

    private void FindSceneSpecificReferences()
    {
        // Finds active Light2D components to avoid deprecation warnings
        Light2D[] lightsInScene = FindObjectsByType<Light2D>(FindObjectsInactive.Exclude);

        foreach (Light2D light in lightsInScene)
        {
            if (light.lightType == Light2D.LightType.Global)
            {
                globalLight = light;
                break;
            }
        }
    }

    private void InitializeSpellDictionary()
    {
        EnsureInventoryReference();

        if (keywordRecognizer != null)
        {
            if (keywordRecognizer.IsRunning) keywordRecognizer.Stop();
            keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
            keywordRecognizer.Dispose();
            keywordRecognizer = null;
        }

        spellDictionary = new Dictionary<string, System.Action>();
        List<string> activeKeywords = new List<string>();

        if (playerInventory != null)
        {
            if (playerInventory.HasLightCommand)
            {
                activeKeywords.Add(lightPhrase);
                spellDictionary.Add(lightPhrase, LetThereBeLight);
            }

            if (playerInventory.HasSpawnCommand)
            {
                activeKeywords.Add(spawnPhrase);
                spellDictionary.Add(spawnPhrase, SpawnPrefab);
            }

            if (playerInventory.HasInvisCommand)
            {
                activeKeywords.Add(invisPhrase);
                spellDictionary.Add(invisPhrase, TriggerInvisibility);
            }
        }
        else
        {
            // Logs the path to the problematic object and allows you to click it to highlight it
            Debug.LogError($"[VoiceSpells] PlayerInventory component is missing on GameObject: '{gameObject.name}'! (Path: {GetGameObjectPath(gameObject)})", this);
            return;
        }

        if (activeKeywords.Count > 0)
        {
            keywordRecognizer = new KeywordRecognizer(activeKeywords.ToArray());
            keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
            Debug.Log($"[VoiceSpells] Keyword Recognizer initialized with {activeKeywords.Count} active spells.");
        }
    }

    private void StartListening()
    {
        if (keywordRecognizer == null || isListeningForSpells) return;

        isListeningForSpells = true;

        if (MicManager.Instance != null) MicManager.Instance.PauseMicForSpeechRecognition();

        keywordRecognizer.Start();
        Debug.Log("Listening for spells...");
    }

    private void StopListening()
    {
        if (keywordRecognizer == null || !isListeningForSpells) return;

        isListeningForSpells = false;

        if (keywordRecognizer.IsRunning) keywordRecognizer.Stop();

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
            Vector3 pos = spawnLocation != null ? spawnLocation.position : transform.position;
            Instantiate(prefabToSpawn, pos, Quaternion.identity);
        }
    }

    private void TriggerInvisibility()
    {
        if (playerSprite != null)
        {
            if (invisCoroutine != null) StopCoroutine(invisCoroutine);
            invisCoroutine = StartCoroutine(InvisibilityRoutine());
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
        if (keywordRecognizer != null)
        {
            if (keywordRecognizer.IsRunning) keywordRecognizer.Stop();
            keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
            keywordRecognizer.Dispose();
        }
    }

    // Diagnostic helper to print the exact object path in your hierarchy
    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        while (obj.transform.parent != null)
        {
            obj = obj.transform.parent.gameObject;
            path = obj.name + "/" + path;
        }
        return path;
    }
}