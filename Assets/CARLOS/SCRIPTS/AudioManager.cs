using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public Sound[] musicSounds, sfxSounds;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(string name)
    {
        Sound s = Array.Find(musicSounds, x => x.name == name);
        if (s == null) { Debug.LogWarning("Music Not Found: " + name); }
        else
        {
            // Apply music-specific pitch if you want, though usually 1.0 is fine
            musicSource.pitch = s.pitch;
            musicSource.clip = s.clip;
            musicSource.Play();
        }
    }

    public void PlaySFX(string name)
    {
        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null) { Debug.LogWarning("SFX Not Found: " + name); }
        else
        {
            // Set the pitch of the source to the sound's custom pitch before playing
            sfxSource.pitch = s.pitch;
            sfxSource.PlayOneShot(s.clip);
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        musicSource.volume = volume;
    }
}

[Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;

    // This adds the slider to your Inspector
    [Range(0.1f, 3f)]
    public float pitch = 1f;
}