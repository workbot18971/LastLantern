using UnityEngine;

public class GameScoreManager : MonoBehaviour
{
    public static GameScoreManager Instance { get; private set; }

    [Header("Score Tracking")]
    [SerializeField] private int currentScore = 0;

    void Awake()
    {
        // Simple Singleton pattern so items can easily find this script
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        Debug.Log($"Score Updated! +{amount} points. Total Score: {currentScore}");

        // UI code can be hooked up here later!
    }
}