using UnityEngine;

public class StandardSpiralSpawnStrategy : SpawnObstacleStrategy
{
    public override TunnelPoint Begin { get; }
    public override TunnelPoint End { get; }
    public override float TunnelRadius { get; }

    private bool _clockwise = true;
    private int _numberOfObstacle;
    private int _loops;
    private ObjectPool _configurableObstacles;

    private ObstacleName _obstacleName;

    public StandardSpiralSpawnStrategy(ObjectPool pool, ObstacleName obstacleName, TunnelPoint begin, TunnelPoint end, float radius, int count, int loops, bool clockwise = true)
    {
        _configurableObstacles = pool;
        _obstacleName = obstacleName;
        Begin = begin;
        End = end;
        TunnelRadius = radius;
        _clockwise = clockwise;
        _numberOfObstacle = count;
        _loops = loops;
    }

    public override void ExecuteStrategy(Vector3 spawnOrigin)
    {
        float clockwise = _clockwise ? 1f : -1f;

        float angleStep = (End.angle + clockwise * _loops * 360 - Begin.angle) / _numberOfObstacle;
        float zPositionStep = (End.zPosition - Begin.zPosition) / _numberOfObstacle;
        ActiveObstacles.Clear();

        for (int i = 0; i < _numberOfObstacle; i++)
        {
            GameObject obstacle = _configurableObstacles.GetObject();
            obstacle.TryGetComponent<ConfigurableObstacle>(out var script);
            script.Initialize(_obstacleName);
            obstacle.transform.position = new Vector3(spawnOrigin.x, spawnOrigin.y, spawnOrigin.z + i *zPositionStep);
            obstacle.transform.localRotation = Quaternion.Euler(0, 0, Begin.angle + i * angleStep);
            obstacle.SetActive(true);

            ActiveObstacles.Add(obstacle);
        }
    }
}
