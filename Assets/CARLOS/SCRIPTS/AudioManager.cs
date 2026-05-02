using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    // We keep the static instance so your MainMenu can still find it easily
    public static AudioManager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public Sound[] musicSounds, sfxSounds;

    private void Awake()
    {
        // We set the instance to 'this' every time a new scene starts
        instance = this;

        // REMOVED: DontDestroyOnLoad(gameObject);
        // This ensures the manager is deleted when the scene changes.
    }

    public void PlayMusic(string name)
    {
        Sound s = Array.Find(musicSounds, x => x.name == name);
        if (s == null) { Debug.LogWarning("Music Not Found: " + name); }
        else
        {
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

    [Range(0.1f, 3f)]
    public float pitch = 1f;
}