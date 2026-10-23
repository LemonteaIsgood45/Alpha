using System.Collections.Generic;
using UnityEngine;

public class StandardSpiralSpawnStrategy : SpawnObstacleStrategy
{
    public override TunnelPoint Begin { get; }
    public override TunnelPoint End { get; }
    public override float TunnelRadius { get; }
    private GameObject _strategyEndPoint;
    public override GameObject StrategyEndPoint => _strategyEndPoint;

    private bool _clockwise = true;
    private int _numberOfObstacle;
    private int _loops;
    private ObjectPool _configurableObstaclePool;
    private ObstacleName _obstacleName;

    public StandardSpiralSpawnStrategy(ObjectPool configurableObstaclePool, ObstacleName obstacleName, TunnelPoint begin, TunnelPoint end, float radius, int numberOfObstacle, int loops, bool clockwise = true)
    {
        _configurableObstaclePool = configurableObstaclePool;
        _obstacleName = obstacleName;
        Begin = begin;
        End = end;
        TunnelRadius = radius;
        _clockwise = clockwise;
        _numberOfObstacle = numberOfObstacle;
        _loops = loops;
    }

    public override void ExecuteStrategy(Vector3 spawnOrigin)
    {
        float clockwise = _clockwise ? 1f : -1f;

        float angleStep = (End.angle + clockwise * _loops * 360 - Begin.angle) / _numberOfObstacle;
        float zPositionStep = (End.zPosition - Begin.zPosition) / _numberOfObstacle;
        ActiveGameObject.Clear();

        for (int i = 0; i < _numberOfObstacle; i++)
        {
            GameObject obstacle = _configurableObstaclePool.GetObject();
            obstacle.TryGetComponent<ConfigurableObstacle>(out var script);
            script.Initialize(_obstacleName);
            
            obstacle.transform.position = new Vector3(spawnOrigin.x, spawnOrigin.y, spawnOrigin.z + i *zPositionStep);
            obstacle.transform.localRotation = Quaternion.Euler(0, 0, Begin.angle + i * angleStep);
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
        return new StandardSpiralSpawnStrategy(
            configurableObstaclePool: this._configurableObstaclePool,
            obstacleName: this._obstacleName,
            begin: this.Begin,
            end: this.End,
            radius: this.TunnelRadius,
            numberOfObstacle: this._numberOfObstacle,
            loops: this._loops,
            clockwise: this._clockwise
            );
    }
}
