using UnityEngine;
using TMPro; // Required for TextMesh Pro UI elements

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("UI Settings")]
    [Tooltip("Drag your TextMeshPro - Text (UI) element here.")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Tooltip("Custom prefix before the actual score value.")]
    [SerializeField] private string scorePrefix = "Score: ";

    private int totalScore = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Detach this GameObject from any parent so it becomes a root object
        transform.SetParent(null);

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Set the initial visual score display
        UpdateScoreUI();
    }

    public void AddScore(int points)
    {
        totalScore += points;
        Debug.Log($"[Score] +{points} pts | Total Score: {totalScore}");
        UpdateScoreUI();
    }

    public void ResetScore()
    {
        totalScore = 0;
        Debug.Log("[Score] Score reset to 0.");
        UpdateScoreUI();
    }

    public int GetScore() => totalScore;

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"{scorePrefix}{totalScore}";
        }
    }
}