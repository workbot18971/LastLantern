using UnityEngine;

public class MicManager : MonoBehaviour
{
    // Singleton instance so any script can access it globally
    public static MicManager Instance { get; private set; }

    [Header("Microphone Settings")]
    [Tooltip("Leave empty for default mic")]
    public string micName;
    public int sampleRate = 44100;
    [Tooltip("Buffer length. Needs to be long enough for the speaker broadcast. 10-20 seconds is good.")]
    public int bufferLengthSeconds = 15;

    // The single clip and volume that other scripts will read from
    public AudioClip GlobalMicClip { get; private set; }
    public float CurrentVolume { get; private set; }

    private int sampleWindow = 128;
    private float[] audioSamples;

    void Awake()
    {
        // Setup Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        audioSamples = new float[sampleWindow];
    }

    void Start()
    {
        if (Microphone.devices.Length > 0)
        {
            if (string.IsNullOrEmpty(micName)) micName = Microphone.devices[0];

            // Start the mic ONCE for the whole game
            GlobalMicClip = Microphone.Start(micName, true, bufferLengthSeconds, sampleRate);
            Debug.Log("MicManager ONLINE: Using " + micName);
        }
        else
        {
            Debug.LogError("MicManager ERROR: No microphone detected!");
        }
    }

    void Update()
    {
        if (GlobalMicClip != null && Microphone.IsRecording(micName))
        {
            CurrentVolume = CalculateVolume();
        }
    }

    private float CalculateVolume()
    {
        int micPosition = Microphone.GetPosition(micName) - sampleWindow;

        // FMOD FIX: If the position is negative or out of bounds, bail out to prevent C++ crash
        if (micPosition < 0 || micPosition + sampleWindow > GlobalMicClip.samples) return 0f;

        GlobalMicClip.GetData(audioSamples, micPosition);

        float sum = 0f;
        for (int i = 0; i < sampleWindow; i++)
        {
            sum += Mathf.Abs(audioSamples[i]);
        }

        return sum / sampleWindow;
    }

    void OnDestroy()
    {
        if (Microphone.IsRecording(micName))
        {
            Microphone.End(micName);
        }
    }

    public void PauseMicForSpeechRecognition()
    {
        if (Microphone.IsRecording(micName))
        {
            Microphone.End(micName);
            GlobalMicClip = null;
            CurrentVolume = 0f;
            Debug.Log("MicManager: Paused to allow spellcasting.");
        }
    }

    public void ResumeMicAfterSpeechRecognition()
    {
        if (!Microphone.IsRecording(micName))
        {
            GlobalMicClip = Microphone.Start(micName, true, bufferLengthSeconds, sampleRate);
            Debug.Log("MicManager: Resumed standard listening.");
        }
    }
}