using NUnit.Framework.Constraints;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ObstaclePoolManager : MonoBehaviour
{
    public static ObstaclePoolManager instance;
    private struct ObstaclePool
    {
        public ObjectPool objectPool;
        public ObstacleData obstacleData;
    }
    private Dictionary<ObstacleName, ObstaclePool> _pools = new();
    private List<ObstacleName> _registeredObstacleName = new();

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.Log("Obstacle manager destroyed");
            Destroy(instance);
            return;
        }

        instance = this;

        ObjectPool[] pools = GetComponents<ObjectPool>();

        foreach (ObjectPool pool in pools)
        {
            if (pool.poolObject == null)
            {
                return;
            }

            if (pool.poolObject.TryGetComponent<ObstacleContainer>(out var script))
            {
                _pools.Add(script.data.obstacleName, new ObstaclePool { objectPool = pool, obstacleData = script.data });
                _registeredObstacleName.Add(script.data.obstacleName);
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

        if (_pools.TryGetValue(obstacleName, out var pool))
        {
            for (int i = 0; i < count; i++)
            {
                obstacles.Add(pool.objectPool.GetObject());
            }
        } 
        else
        {
            Debug.LogError($"GetObstaclesByName func, obstacleName: '{obstacleName}'");
        }

        return obstacles;
    }

    public List<ObstacleName> GetRegisteredObstacleName()
    {
        List<ObstacleName> obstacleNames = new List<ObstacleName>();
        foreach (var obstacleName in _registeredObstacleName)
        {
            obstacleNames.Add(obstacleName);
        }
        return obstacleNames;
    }

    public int GetMaxMultiCountByName(ObstacleName obstacleName)
    {
        if (_pools.TryGetValue(obstacleName, out var pool))
        {
            return pool.obstacleData.maxMultiSpawnCount;
        }
        else
        {
            Debug.Log($"Could not find max multi spawn for {obstacleName}");
            return 0;
        }
    }

    public void ReturnObstacle(ObstacleName obstacleName, GameObject obstacleObj)
    {
        if (_pools.TryGetValue(obstacleName, out var pool))
        {
            pool.objectPool.ReturnObject(obstacleObj);
        }
        else
        {
            Debug.LogError($"Can not find the object pool, obstacleName '{obstacleName}'");
        }
    }

    public ObstacleName OnRandomGetObstacleName()
    {
        if (_registeredObstacleName == null || _registeredObstacleName.Count == 0)
        {
            Debug.Log("No obstacles registered in ObstaclePoolManager!");
            return default;
        }

        int randomIndex = Random.Range(0, _registeredObstacleName.Count);
        return _registeredObstacleName[randomIndex];
    }
}
