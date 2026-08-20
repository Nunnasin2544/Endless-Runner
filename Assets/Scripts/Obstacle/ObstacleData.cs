using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Obstacle/Obstacle Data")]
public class ObstacleData : ScriptableObject
{
    [Header("Obstacle Settings")]
    public string ObstacleId;
    public Obstacle Prefab;
    public float UnlockTime = 0f;
    public float SpawnWeight = 1f;
    public int PoolSize = 5;

    [Header("Gap Settings")]
    public float EarlyMinGapTime = 1.2f;
    public float EarlyMaxGapTime = 1.6f;

    public float EndMinGapTime = 0.6f;
    public float EndMaxGapTime = 0.85f;
}