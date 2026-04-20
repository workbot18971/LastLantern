using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    // The "Instance" allows other scripts to find this one easily
    public static AudioManager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public Sound[] musicSounds, sfxSounds;

    private void Awake()
    {
        // Singleton Setup: Ensures only one AudioManager exists
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keeps audio playing between levels
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Call this for Background Music
    public void PlayMusic(string name)
    {
        Sound s = Array.Find(musicSounds, x => x.name == name);
        if (s == null) { Debug.LogWarning("Music Not Found: " + name); }
        else
        {
            musicSource.clip = s.clip;
            musicSource.Play();
        }
    }

    // Call this for Sound Effects (can play multiple at once)
    public void PlaySFX(string name)
    {
        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null) { Debug.LogWarning("SFX Not Found: " + name); }
        else
        {
            sfxSource.PlayOneShot(s.clip);
        }
    }

    // Method to stop music instantly
    public void StopMusic()
    {
        musicSource.Stop();
        musicSource.volume = 0;
    }

    // Method to set volume (used by the Coroutine)
    public void SetMusicVolume(float volume)
    {
        musicSource.volume = volume;
    }
}

// A custom class to make the Inspector look nice
[Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
}