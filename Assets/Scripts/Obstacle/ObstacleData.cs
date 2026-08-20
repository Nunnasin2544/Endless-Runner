using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Obstacle/Obstacle Data")]
public class ObstacleData : ScriptableObject
{
    public string ObstacleId;
    public Obstacle Prefab;
    public float UnlockTime = 0f;
    public float SpawnWeight = 1f;
    public int PoolSize = 5;
}