using System.Collections.Generic;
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

        pendingObstacleData = PickRandomAvailableObstacle();
        nextSpawnDistance = CalculateNextSpawnDistance(pendingObstacleData);
    }

    private void Update()
    {
        float speed = GameSpeedManager.Instance.CurrentSpeed;
        distanceSinceLastSpawn += speed * Time.deltaTime;

        if (distanceSinceLastSpawn >= nextSpawnDistance)
        {
            SpawnObstacle(pendingObstacleData);
            distanceSinceLastSpawn = 0f;

            pendingObstacleData = PickRandomAvailableObstacle();
            nextSpawnDistance = CalculateNextSpawnDistance(pendingObstacleData);
        }
    }

    private float CalculateNextSpawnDistance(ObstacleData data)
    {
        float speed = GameSpeedManager.Instance.CurrentSpeed;
        float elapsed = GameSpeedManager.Instance.ElapsedTime;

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

    private ObstacleData PickRandomAvailableObstacle()
    {
        float elapsed = GameSpeedManager.Instance.ElapsedTime;

        List<ObstacleData> available = new();
        foreach (var data in obstacles)
        {
            if (elapsed >= data.UnlockTime)
                available.Add(data);
        }

        if (available.Count == 0)
            return null;

        float totalWeight = 0f;
        foreach (var data in available) totalWeight += data.SpawnWeight;

        float randomValue = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var data in available)
        {
            cumulative += data.SpawnWeight;

            if (randomValue <= cumulative)
                return data;
        }

        return available[available.Count - 1];
    }
}