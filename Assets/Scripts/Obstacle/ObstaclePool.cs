using System.Collections.Generic;
using UnityEngine;

public class ObstaclePool : MonoBehaviour
{
    public static ObstaclePool Instance { get; private set; }

    [Header("Spawn Positions")]
    [SerializeField]
    private List<Transform> spawnPos;

    private readonly Dictionary<string, Queue<Obstacle>> obstaclePools = new();
    private readonly Dictionary<Obstacle, string> obstacleIds = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void PreloadObstacle(ObstacleData data)
    {
        if (!obstaclePools.ContainsKey(data.ObstacleId))
            obstaclePools[data.ObstacleId] = new Queue<Obstacle>();

        for (int i = 0; i < data.PoolSize; i++)
        {
            int spawnPosIndex = int.Parse(data.ObstacleId) - 1;
            Obstacle obj = Instantiate(data.Prefab, spawnPos[spawnPosIndex]);

            obj.gameObject.SetActive(false);
            obstacleIds[obj] = data.ObstacleId;
            obstaclePools[data.ObstacleId].Enqueue(obj);
        }
    }

    public Obstacle GetObstacle(ObstacleData data)
    {
        if (!obstaclePools.ContainsKey(data.ObstacleId))
            obstaclePools[data.ObstacleId] = new Queue<Obstacle>();

        Queue<Obstacle> queue = obstaclePools[data.ObstacleId];
        Obstacle obj;

        if (queue.Count > 0)
        {
            obj = queue.Dequeue();
        }
        else
        {
            int spawnPosIndex = int.Parse(data.ObstacleId) - 1;
            obj = Instantiate(data.Prefab, spawnPos[spawnPosIndex]);
            obstacleIds[obj] = data.ObstacleId;
        }

        obj.gameObject.SetActive(true);
        return obj;
    }

    public void ReleaseObstacle(Obstacle obj)
    {
        obj.gameObject.SetActive(false);

        if (obstacleIds.TryGetValue(obj, out string id))
        {
            if (!obstaclePools.ContainsKey(id))
                obstaclePools[id] = new Queue<Obstacle>();

            obstaclePools[id].Enqueue(obj);
        }
        else
            Destroy(obj);
    }
}