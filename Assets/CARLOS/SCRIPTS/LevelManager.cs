using UnityEngine;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Level Settings")]
    [SerializeField] private string levelMusicName;
    [SerializeField] private float musicFadeInDuration = 2f;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Start the music immediately when the level loads
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(levelMusicName);
        }
    }

    public void OnPlayerDeath()
    {
        StopAllCoroutines();
        if (AudioManager.instance != null)
        {
            // Use the new method we just created
            AudioManager.instance.StopMusic();
        }

        StartCoroutine(MusicRecoverySequence());
    }

    private IEnumerator MusicRecoverySequence()
    {
        yield return new WaitForSeconds(5f);

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(levelMusicName);

            float currentTime = 0;
            while (currentTime < musicFadeInDuration)
            {
                currentTime += Time.deltaTime;
                // Set volume through the AudioManager instance
                float newVolume = Mathf.Lerp(0, 1, currentTime / musicFadeInDuration);
                AudioManager.instance.SetMusicVolume(newVolume);
                yield return null;
            }
            AudioManager.instance.SetMusicVolume(1); // Ensure it hits exactly 1
        }
    }
}