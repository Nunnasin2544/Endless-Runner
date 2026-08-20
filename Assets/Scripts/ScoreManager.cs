using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public float CurrentScore { get; private set; }
    public static int HighScore { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    [Header("Score Settings")]
    [SerializeField] private float scoreMultiplier = 1f;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UpdateHighScoreUI();
    }

    private void Update()
    {
        float speed = GameSpeedManager.Instance.CurrentSpeed;
        CurrentScore += speed * scoreMultiplier * Time.deltaTime;

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {Mathf.FloorToInt(CurrentScore):N0}";
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null)
            highScoreText.text = HighScore.ToString();
    }

    public void SubmitFinalScore()
    {
        int finalScore = Mathf.FloorToInt(CurrentScore);

        if (finalScore > HighScore)
            HighScore = finalScore;

        UpdateHighScoreUI();
    }
}