using UnityEngine;

public class SceneAudioManager : MonoBehaviour
{
    [Header("Settings")]
    public string musicToPlay = "MenuTheme";

    // We use a static flag to ensure it doesn't double-trigger 
    // if the object is accidentally duplicated.
    private bool _hasStartedMusic = false;

    void Start()
    {
        PlaySceneMusic();
    }

    public void PlaySceneMusic()
    {
        if (_hasStartedMusic) return;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(musicToPlay);
            _hasStartedMusic = true;
        }
        else
        {
            Debug.LogWarning($"SceneAudioManager: No AudioManager found in scene to play {musicToPlay}!");
        }
    }
}