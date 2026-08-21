using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Types")]
    [SerializeField]
    private List<ObstacleData> obstacles;

    [Header("Difficult Settings")]
    [SerializeField]
    private float difficultyRampDuration = 90f;

    private ObstacleData pendingObstacleData;
    private float distanceSinceLastSpawn = 0f;
    private float nextSpawnDistance;

    private void Start()
    {
        foreach (var data in obstacles)
            ObstaclePool.Instance.PreloadObstacle(data);

        pendingObstacleData = PickRandomObstacle();
        nextSpawnDistance = CalculateNextSpawnDistance(pendingObstacleData);
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver)
            return;

        float speed = GameManager.Instance.CurrentSpeed;
        distanceSinceLastSpawn += speed * Time.deltaTime;

        if (distanceSinceLastSpawn >= nextSpawnDistance)
        {
            SpawnObstacle(pendingObstacleData);
            distanceSinceLastSpawn = 0f;

            pendingObstacleData = PickRandomObstacle();
            nextSpawnDistance = CalculateNextSpawnDistance(pendingObstacleData);
        }
    }

    private ObstacleData PickRandomObstacle()
    {
        float score = ScoreManager.Instance.CurrentScore;

        List<ObstacleData> available = obstacles
            .Where(data => score >= data.UnlockScore && data.SpawnWeight > 0)
            .ToList();

        if (available.Count == 0)
            return null;

        float totalWeight = available.Sum(data => data.SpawnWeight);
        float randomValue = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var data in available)
        {
            cumulative += data.SpawnWeight;

            if (randomValue <= cumulative)
                return data;
        }

        return available[^1];
    }

    private float CalculateNextSpawnDistance(ObstacleData data)
    {
        float speed = GameManager.Instance.CurrentSpeed;
        float elapsed = GameManager.Instance.ElapsedTime;

        float difficulty = Mathf.Clamp01(elapsed / difficultyRampDuration);

        float currentMinGap = Mathf.Lerp(data.EarlyMinGapTime, data.EndMinGapTime, difficulty);
        float currentMaxGap = Mathf.Lerp(data.EarlyMaxGapTime, data.EndMaxGapTime, difficulty);

        float gapTime = Random.Range(currentMinGap, currentMaxGap);

        return speed * gapTime;
    }

    private void SpawnObstacle(ObstacleData data)
    {
        if (data == null)
            return;

        Obstacle obj = ObstaclePool.Instance.GetObstacle(data);
        obj.transform.position = obj.transform.parent.position;
    }
}