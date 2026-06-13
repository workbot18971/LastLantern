using UnityEngine;

public class WhisperVolumeListener : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    [Range(0.0f, 0.5f)]
    public float sensitivityThreshold = 0.05f;

    [Header("Monster Settings")]
    public GameObject monster;
    public bool isMonsterAwake = false;

    void Update()
    {
        // Don't run if the mic isn't ready or the monster is already awake
        if (MicManager.Instance == null || isMonsterAwake) return;

        // Ask the MicManager for the volume
        float currentVolume = MicManager.Instance.CurrentVolume;

        if (currentVolume > sensitivityThreshold)
        {
            WakeMonster();
        }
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
}