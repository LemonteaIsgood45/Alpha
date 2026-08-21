using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework.Constraints;

public class ObstaclePoolManager : MonoBehaviour
{
    public static ObstaclePoolManager instance;
    private struct PoolDifficultyInfo
    {
        public ObstacleName obstacleName;
        public ObjectPool pool;
        public int maxMultiSpawnCount;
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

            if (pool.poolObject.TryGetComponent<ObstacleContainer>(out var script))
            {
                registeredPools.Add(new PoolDifficultyInfo
                {
                    obstacleName = script.data.obstacleName,
                    pool = pool,
                    maxMultiSpawnCount = script.data.maxMultiSpawnCount,
                });
            }
            else
            {
                Debug.LogWarning($"Prefab '{pool.poolObject.name}' in ObjectPool is missing ObstacleData component!");
            }
        }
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

    public List<ObstacleName> GetRegisteredObstacleName()
    {
        List<ObstacleName> obstacleNames = new List<ObstacleName>();
        foreach (var info in registeredPools)
        {
            obstacleNames.Add(info.obstacleName);
        }
        return obstacleNames;
    }

    public int GetMaxMultiCountByName(ObstacleName obstacleName)
    {
        int index = registeredPools.FindIndex(
            p => p.obstacleName == obstacleName
        );

        if (index >= 0)
        {
            return registeredPools[index].maxMultiSpawnCount;
        }

        Debug.Log($"Could not find max multi spawn for {obstacleName}");
        return 0;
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

    public ObstacleName OnRandomGetObstacleName()
    {
        if (registeredPools == null || registeredPools.Count == 0)
        {
            Debug.Log("No obstacles registered in ObstaclePoolManager!");
            return default;
        }

        int randomIndex = Random.Range(0, registeredPools.Count);
        return registeredPools[randomIndex].obstacleName;
    }
}
