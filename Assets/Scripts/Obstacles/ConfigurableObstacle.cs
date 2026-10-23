using System.Collections.Generic;
using UnityEngine;

public class ConfigurableObstacle : MonoBehaviour
{
    private List<GameObject> _loadedObstacles;
    private ObstacleBehaviorConfig _behavior;
    private int _multiSpawnCount;
    private ObstacleName _obstacleName;

    public void Initialize(ObstacleName obstacleName, int count = 1, ObstacleBehaviorConfig obstacleBehaviorConfigs = null)
    {
        _multiSpawnCount = ObstaclePoolManager.instance.GetMaxMultiCountByName(obstacleName);
        _obstacleName = obstacleName;

        if (count <= 0)
        {
            Debug.LogError("Why even use this?");
            return;
        }

        if (count > _multiSpawnCount)
        {
            Debug.LogError($"Count is larger than the max spawn count: {gameObject.name}, {obstacleName}, {count} count");
            return;
        }

        var data = ObstaclePoolManager.instance.GetObstaclesByName(obstacleName, count);
        _loadedObstacles = data.Obstacles;

        for (int i = 0; i < _loadedObstacles.Count; i++)
        {
            GameObject obstacle = _loadedObstacles[i];

            obstacle.SetActive(true);
            obstacle.transform.SetParent(transform, worldPositionStays: false);
            obstacle.transform.localPosition = Vector3.zero;
            obstacle.TryGetComponent<Rigidbody>(out Rigidbody rb);

            float angle = GetStrategyAngle(data.ObstacleData.strategyEnum, i, count, _multiSpawnCount);
            obstacle.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        if (obstacleBehaviorConfigs != null)
        {
            _behavior = obstacleBehaviorConfigs;
        }
    }

    private float GetStrategyAngle(ObstacleMultiSpawnStrategyEnum strategy, int index, int currentCount, int maxCount)
    {
        switch (strategy)
        {
            case ObstacleMultiSpawnStrategyEnum.Equiangular:
                // Spreads obstacles evenly across 360 degrees using maxCount slots
                float step = 360f / maxCount;
                return index * step;

            case ObstacleMultiSpawnStrategyEnum.Perpendicular:
                // Rotates 90 degrees per index
                return index * 90f;

            case ObstacleMultiSpawnStrategyEnum.Across:
                // Alternate opposite sides (0°, 180°, 0°, 180°...)
                return (index % 2) * 180f;

            case ObstacleMultiSpawnStrategyEnum.None:
            default:
                return 0f;
        }
    }

    private void Update()
    {
        _behavior?.Process(transform);
    }

    public void ReturnObstacles()
    {
        foreach (var obstacle in _loadedObstacles)
        {
            obstacle.transform.SetParent(null);
            ObstaclePoolManager.instance.ReturnObstacle(_obstacleName, obstacle);
        }
        _loadedObstacles.Clear();
    }
}
