using UnityEngine;
using System.Collections.Generic;

public class ObstaclePoolManager : MonoBehaviour
{
    public static ObstaclePoolManager instance;
    private struct PoolDifficultyInfo
    {
        public ObstacleName obstacleName;
        public ObjectPool pool;
        public int maxMultiSpawnCount;
        public int difficulty;
    }
    private List<PoolDifficultyInfo> registeredPools = new List<PoolDifficultyInfo>();

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log("Obstacle manager destroyed");
            Destroy(instance);
            return;
        }

        instance = this;
    }

    private void Start()
    {
        ObjectPool[] pools = GetComponents<ObjectPool>();

        foreach (ObjectPool pool in pools)
        {
            if (pool.poolObject == null)
            {
                return;
            }

            if (pool.poolObject.TryGetComponent<ObstacleData>(out var data))
            {
                registeredPools.Add(new PoolDifficultyInfo
                {
                    obstacleName = data.obstacleName,
                    pool = pool,
                    maxMultiSpawnCount = data.maxMultiSpawnCount,
                    difficulty = data.difficulty
                });
            }
            else
            {
                Debug.LogWarning($"Prefab '{pool.poolObject.name}' in ObjectPool is missing ObstacleData component!");
            }
        }
    }

    public (ObstacleName obstacleName, int maxMultiSpawnCount) GetObstacleNameByDifficulty(int targetDifficulty)
    {
        bool found = false;
        PoolDifficultyInfo validPoolInfos = new PoolDifficultyInfo();

        foreach (var info in registeredPools)
        {
            if (targetDifficulty == info.difficulty)
            {
                validPoolInfos = info;
                found = true;
            }
        }

        if (found == false)
        {
            Debug.LogWarning($"No pool matches difficulty level {targetDifficulty}!");
            return (ObstacleName.NoName, 0);
        }

        return (validPoolInfos.obstacleName, validPoolInfos.maxMultiSpawnCount);
    }

    public List<GameObject> GetObstaclesByName(ObstacleName obstacleName, int count)
    {
        List<GameObject> obstacles = new List<GameObject>();
        foreach (var info in registeredPools)
        {
            if (obstacleName == info.obstacleName)
            {
                for (int i = 0; i < count; i++)
                {
                    obstacles.Add(info.pool.GetObject());
                }
                break;
            }
        }

        return obstacles;
    }

    public void ReturnObstacle(ObstacleName obstacleName, GameObject obstacleObj)
    {
        var info = registeredPools.Find(p => p.obstacleName == obstacleName);
        if (info.pool != null)
        {
            info.pool.ReturnObject(obstacleObj);
        }
        else
        {
            Debug.LogWarning($"Could not find pool for obstacle name '{obstacleName}' to return object.");
        }
    }
}
