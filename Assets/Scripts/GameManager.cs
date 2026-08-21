using System.Collections;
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

    [Header("Hit Feedback")]
    [SerializeField]
    private CameraShake targetCamera;

    [SerializeField]
    private float shakeDuration = 0.2f;

    [SerializeField]
    private float shakeMagnitude = 0.15f;

    [SerializeField]
    private float hitStopDuration = 0.05f;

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

    public void OnGameOver()
    {
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        ScoreManager.Instance.SubmitFinalScore();

        targetCamera.Shake(shakeDuration, shakeMagnitude);
        yield return DoHitStop(hitStopDuration);

        SetGameOver();
    }

    private IEnumerator DoHitStop(float duration)
    {
        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = previousTimeScale;
    }

    private void SetGameOver()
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