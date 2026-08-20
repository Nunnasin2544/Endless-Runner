using UnityEngine;

public class GameSpeedManager : MonoBehaviour
{
    public static GameSpeedManager Instance { get; private set; }
    public float CurrentSpeed { get; private set; }
    public float ElapsedTime { get; private set; }

    [Header("Speed Settings")]
    [SerializeField]
    private float startSpeed = 5f;

    [SerializeField]
    private float maxSpeed = 20f;

    [SerializeField]
    private float accelerationPerSecond = 0.1f;

    [SerializeField]
    private float currentSpeed = 0f; // for test

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CurrentSpeed = startSpeed;
    }

    private void Update()
    {
        ElapsedTime += Time.deltaTime;
        CurrentSpeed = Mathf.Min(startSpeed + accelerationPerSecond * ElapsedTime, maxSpeed);
        currentSpeed = CurrentSpeed;
    }
}