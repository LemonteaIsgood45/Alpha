using UnityEngine;

public class StepAngleSpawnStrategy : SpawnObstacleStrategy
{
    public override TunnelPoint Begin { get; }
    public override TunnelPoint End { get; }
    public override float TunnelRadius { get; }

    private GameObject _strategyEndPoint;
    public override GameObject StrategyEndPoint => _strategyEndPoint;

    private ObjectPool _configurableObstaclePool;
    private ObstacleName _obstacleName;
    private float _angleStep; 
    private int _numberOfObstacle;
    private int _obstaclesPerSpawn;

    public StepAngleSpawnStrategy(
        ObjectPool configurableObstaclePool,
        ObstacleName obstacleName,
        TunnelPoint begin,
        TunnelPoint end,
        float radius,
        float angleStep,
        int numberOfObstacle,
        int obstaclesPerSpawn = 1)
    {
        _configurableObstaclePool = configurableObstaclePool;
        _obstacleName = obstacleName;
        Begin = begin;
        End = end;
        TunnelRadius = radius;
        _angleStep = angleStep;
        _numberOfObstacle = numberOfObstacle;
        _obstaclesPerSpawn = obstaclesPerSpawn;
    }

    public override void ExecuteStrategy(Vector3 spawnOrigin)
    {
        ActiveGameObject.Clear();

        float zPositionStep = (End.zPosition - Begin.zPosition) / _numberOfObstacle;

        for (int i = 0; i < _numberOfObstacle; i++)
        {
            GameObject obstacle = _configurableObstaclePool.GetObject();
            if (obstacle.TryGetComponent<ConfigurableObstacle>(out var script))
            {
                script.Initialize(_obstacleName, _obstaclesPerSpawn);
            }

            obstacle.transform.position = new Vector3(
                spawnOrigin.x,
                spawnOrigin.y,
                spawnOrigin.z + Begin.zPosition + i * zPositionStep);

            obstacle.transform.localRotation = Quaternion.Euler(0, 0, Begin.angle + i * _angleStep);
            obstacle.SetActive(true);

            ActiveGameObject.Add(obstacle);
        }

        if (ActiveGameObject.Count > 0)
        {
            GameObject lastObstacle = ActiveGameObject[ActiveGameObject.Count - 1];
            _strategyEndPoint = new GameObject("StrategyEndPoint");
            _strategyEndPoint.transform.position = lastObstacle.transform.position + new Vector3(0, 0, zPositionStep);
            _strategyEndPoint.transform.SetParent(lastObstacle.transform, true);
        }
    }

    public override void MoveActiveGameObjects(Vector3 direction, float speed)
    {
        Vector3 moveDelta = direction * speed * Time.deltaTime;

        foreach (var obstacle in ActiveGameObject)
        {
            obstacle.transform.position += moveDelta;
        }
    }

    public override void Cleanup()
    {
        foreach (var obstacle in ActiveGameObject)
        {
            if (obstacle.TryGetComponent<ConfigurableObstacle>(out ConfigurableObstacle script))
            {
                script.ReturnObstacles();
            }
            _configurableObstaclePool.ReturnObject(obstacle);
        }

        ActiveGameObject.Clear();

        if (_strategyEndPoint != null)
        {
            Object.Destroy(_strategyEndPoint);
            _strategyEndPoint = null;
        }
    }

    public override SpawnObstacleStrategy Clone()
    {
        return new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: _obstacleName,
            begin: Begin,
            end: End,
            radius: TunnelRadius,
            angleStep: _angleStep,
            numberOfObstacle: _numberOfObstacle,
            obstaclesPerSpawn: _obstaclesPerSpawn);
    }
}