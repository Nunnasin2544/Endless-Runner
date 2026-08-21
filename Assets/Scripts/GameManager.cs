using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public float CurrentSpeed { get; private set; }
    public float ElapsedTime { get; private set; }
    public bool IsGameOver { get; private set; } = false;

    [Header("Speed Settings")]
    [SerializeField]
    private float startSpeed = 5f;

    [SerializeField]
    private float maxSpeed = 20f;

    [SerializeField]
    private float accelerationPerSecond = 0.1f;

    [SerializeField]
    private float currentSpeed = 0f; // for test

    [Header("Result Settings")]
    [SerializeField]
    private GameObject gameOverPanel;

    [SerializeField]
    private TMP_Text scoreText;

    [SerializeField]
    private Button restartButton;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CurrentSpeed = startSpeed;

        restartButton.interactable = false;
        restartButton.onClick.AddListener(RestartGame);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGameOver)
            RestartGame();

        if (IsGameOver)
            return;

        ElapsedTime += Time.deltaTime;
        CurrentSpeed = Mathf.Min(startSpeed + accelerationPerSecond * ElapsedTime, maxSpeed);
        currentSpeed = CurrentSpeed;
    }

    public void SetGameOver()
    {
        IsGameOver = true;

        scoreText.text = $"Score: {Mathf.FloorToInt(ScoreManager.Instance.CurrentScore):N0}";
        restartButton.interactable = true;
        gameOverPanel.SetActive(true);
    }

    private void RestartGame()
    {
        restartButton.interactable = false;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}