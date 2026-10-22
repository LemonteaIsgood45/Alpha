using System;
using System.Collections.Generic;
using UnityEngine;

public class ObstaclePoolManager : MonoBehaviour
{
    public static ObstaclePoolManager instance;
    [Serializable]
    public struct ObstaclePool
    {
        public ObjectPool objectPool;
        public ObstacleData obstacleData;
    }

    public List<ObstaclePool> Pools = new List<ObstaclePool>();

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

    public (List<GameObject> Obstacles, ObstacleData ObstacleData) GetObstaclesByName(ObstacleName obstacleName, int count)
    {
        List<GameObject> obstacles = new List<GameObject>();

        int index = Pools.FindIndex(pool => pool.obstacleData.obstacleName == obstacleName);

        if (index != -1)
        {
            for (int i = 0; i < count; i++)
            {
                obstacles.Add(Pools[index].objectPool.GetObject());
            }
        } 
        else
        {
            Debug.LogError($"GetObstaclesByName func, obstacleName: '{obstacleName}'");
        }

        return (obstacles, Pools[index].obstacleData);
    }

    public int GetMaxMultiCountByName(ObstacleName obstacleName)
    {
        int index = Pools.FindIndex(p => p.obstacleData.obstacleName == obstacleName);

        if (index != -1)
        {
            return Pools[index].obstacleData.maxMultiSpawnCount;
        }
        else
        {
            Debug.Log($"Could not find max multi spawn for {obstacleName}");
            return 0;
        }
    }

    public void ReturnObstacle(ObstacleName obstacleName, GameObject obstacleObj)
    {
        int index = Pools.FindIndex(p => p.obstacleData.obstacleName == obstacleName);

        if (index != -1)
        {
            Pools[index].objectPool.ReturnObject(obstacleObj);
        }
        else
        {
            Debug.LogError($"Can not find the object pool, obstacleName '{obstacleName}'");
        }
    }

    public ObstacleName OnRandomGetObstacleName()
    {
        if (Pools.Count == 0)
        {
            Debug.Log("No obstacles registered in ObstaclePoolManager!");
            return default;
        }

        int randomIndex = UnityEngine.Random.Range(0, Pools.Count);
        return Pools[randomIndex].obstacleData.obstacleName;
    }
}
