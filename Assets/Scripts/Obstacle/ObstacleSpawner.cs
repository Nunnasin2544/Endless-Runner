using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Types")]
    [SerializeField]
    private List<ObstacleData> obstacles;

    [Header("Gap Settings")]
    [SerializeField]
    private float earlyMinGapTime = 1.2f;

    [SerializeField]
    private float earlyMaxGapTime = 1.6f;

    [SerializeField]
    private float endMinGapTime = 0.6f;

    [SerializeField]
    private float endMaxGapTime = 0.85f;

    [SerializeField]
    private float difficultyRampDuration = 90f;

    private float distanceSinceLastSpawn = 0f;
    private float nextSpawnDistance;

    private void Start()
    {
        foreach (var data in obstacles)
            ObstaclePool.Instance.PreloadObstacle(data);
        
        nextSpawnDistance = CalculateNextSpawnDistance();
    }

    private void Update()
    {
        float speed = GameSpeedManager.Instance.CurrentSpeed;
        distanceSinceLastSpawn += speed * Time.deltaTime;

        if (distanceSinceLastSpawn >= nextSpawnDistance)
        {
            SpawnObstacle();
            distanceSinceLastSpawn = 0f;
            nextSpawnDistance = CalculateNextSpawnDistance();
        }
    }

    private float CalculateNextSpawnDistance()
    {
        float speed = GameSpeedManager.Instance.CurrentSpeed;
        float elapsed = GameSpeedManager.Instance.ElapsedTime;

        float difficulty = Mathf.Clamp01(elapsed / difficultyRampDuration);

        float currentMinGap = Mathf.Lerp(earlyMinGapTime, endMinGapTime, difficulty);
        float currentMaxGap = Mathf.Lerp(earlyMaxGapTime, endMaxGapTime, difficulty);

        float gapTime = Random.Range(currentMinGap, currentMaxGap);

        return speed * gapTime;
    }

    private void SpawnObstacle()
    {
        ObstacleData data = PickRandomAvailableObstacle();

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