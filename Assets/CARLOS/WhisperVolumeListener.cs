using UnityEngine;

public class WhisperVolumeListener : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    [Range(0.0f, 0.5f)]
    public float sensitivityThreshold = 0.05f;

    [Header("Monster Settings")]
    public GameObject monster;
    public bool isMonsterAwake = false;

    private AudioClip micInput;
    private string deviceName;
    private float[] audioSamples = new float[128];

    void Start()
    {
        if (Microphone.devices.Length > 0)
        {
            deviceName = Microphone.devices[0];
            // Start recording. 1 second loop length is sufficient.
            micInput = Microphone.Start(deviceName, true, 1, 44100);
            Debug.Log("Microphone detected: " + deviceName);
        }
        else
        {
            Debug.LogError("No microphone detected!");
        }
    }

    void Update()
    {
        // Don't run if mic isn't working or monster is already awake
        if (micInput == null || isMonsterAwake) return;

        float currentVolume = GetMicVolume();

        if (currentVolume > sensitivityThreshold)
        {
            WakeMonster();
        }
    }

    float GetMicVolume()
    {
        int micPos = Microphone.GetPosition(deviceName);

        // FIX: Ensure we have enough data before calling GetData
        if (micPos < 128) return 0f;

        micInput.GetData(audioSamples, micPos - 128);

        float sum = 0f;
        foreach (float sample in audioSamples)
        {
            sum += sample * sample;
        }
        return Mathf.Sqrt(sum / audioSamples.Length);
    }

    void WakeMonster()
    {
        isMonsterAwake = true;
        Debug.LogWarning("NOISE DETECTED! Monster Waking Up!");

        if (monster != null)
        {
            monster.SetActive(true);
        }
    }

    void OnDestroy()
    {
        if (Microphone.IsRecording(deviceName))
        {
            Microphone.End(deviceName);
        }
    }
}