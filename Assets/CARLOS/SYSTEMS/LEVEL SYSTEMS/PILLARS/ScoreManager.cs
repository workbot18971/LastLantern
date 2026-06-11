using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private int totalScore = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int points)
    {
        totalScore += points;
        Debug.Log($"[Score] +{points} pts | Total Score: {totalScore}");
    }

    public void ResetScore()
    {
        totalScore = 0;
        Debug.Log("[Score] Score reset to 0.");
    }

    public int GetScore() => totalScore;
}