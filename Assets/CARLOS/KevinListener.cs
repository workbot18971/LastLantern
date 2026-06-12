using UnityEngine;
using UnityEngine.Windows.Speech;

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

    [Header("Player Settings")]
    [Tooltip("Drag your Player GameObject here so the script can kill them. If left empty, it will try to find it automatically.")]
    [SerializeField] private PlayerController2D player;

    private KeywordRecognizer keywordRecognizer;

    void Start()
    {
        if (string.IsNullOrEmpty(targetPhrase))
        {
            Debug.LogError("Target Phrase is empty! Please set it in the Inspector.");
            return;
        }

        // If you forgot to assign the player in the inspector, try to find it automatically
        // Updated to use Unity's newer, faster search method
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
            // 1. Output your custom log message
            Debug.Log(debugLogMessage);

            // 2. Spawn the prefab
            SpawnPrefab();

            // 3. Trigger the player's death sequence
            TriggerPlayerDeath();
        }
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