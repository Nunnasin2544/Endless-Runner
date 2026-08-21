using UnityEngine;

public class FrameRateTester : MonoBehaviour
{
    [SerializeField] private int[] testFrameRates = { 30, 60, 144 };
    [SerializeField] private float logIntervalSeconds = 5f;

    private float nextLogTime;

    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        nextLogTime = logIntervalSeconds;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetFrameRate(testFrameRates[0]);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetFrameRate(testFrameRates[1]);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetFrameRate(testFrameRates[2]);

        if (Time.time >= nextLogTime)
        {
            LogSnapshot();
            nextLogTime += logIntervalSeconds;
        }
    }

    private void SetFrameRate(int fps)
    {
        Application.targetFrameRate = fps;
        Debug.Log($"[FrameRateTester] Change to {fps} fps");
    }

    private void LogSnapshot()
    {
        float score = ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0f;
        float speed = GameManager.Instance != null ? GameManager.Instance.CurrentSpeed : 0f;
        float elapsed = GameManager.Instance != null ? GameManager.Instance.ElapsedTime : 0f;

        Debug.Log($"[Snapshot] real-time={Time.time:F1}s | fps={Application.targetFrameRate} | " +
                   $"elapsed={elapsed:F2}s | speed={speed:F2} | score={score:F1} | actualFPS={1f / Time.smoothDeltaTime:F0}");
    }
}