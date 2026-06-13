using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;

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

    [Header("References")]
    [SerializeField] private PlayerController2D player;

    private KeywordRecognizer keywordRecognizer;
    private Coroutine lightCoroutine;
    private Dictionary<string, System.Action> spellDictionary;

    void Start()
    {
        if (player == null) player = FindAnyObjectByType<PlayerController2D>();

        spellDictionary = new Dictionary<string, System.Action>();
        List<string> activeKeywords = new List<string>();

        // Check Memory for Upgrades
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

        // Start Microphone if spells exist
        if (activeKeywords.Count > 0)
        {
            keywordRecognizer = new KeywordRecognizer(activeKeywords.ToArray());
            keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
            keywordRecognizer.Start();
            Debug.Log($"Spell Manager started. Listening for {activeKeywords.Count} spells.");
        }
        else
        {
            Debug.Log("No spells unlocked yet. Microphone is offline.");
        }
    }

    private void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        string spokenWords = args.text;
        if (spellDictionary.ContainsKey(spokenWords))
        {
            Debug.Log($"Spell cast: {spokenWords}");
            spellDictionary[spokenWords].Invoke();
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
            keywordRecognizer.Stop();
            keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;
            keywordRecognizer.Dispose();
        }
    }
}