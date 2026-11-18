using UnityEngine;

public class EmptySpawnStrategy : SpawnObstacleStrategy
{
    public override TunnelPoint Begin { get; }
    public override TunnelPoint End { get; }
    public override float TunnelRadius { get; }

    private GameObject _strategyEndPoint;
    public override GameObject StrategyEndPoint => _strategyEndPoint;

    private float _gapLength;

    public EmptySpawnStrategy(float gapLength = 50f)
    {
        _gapLength = gapLength;
        Begin = new TunnelPoint { angle = 0, radius = 0, zPosition = 0f };
        End = new TunnelPoint { angle = 0, radius = 0, zPosition = gapLength };
        TunnelRadius = 0f;
    }

    public override void ExecuteStrategy(Vector3 spawnOrigin)
    {
        ActiveGameObject.Clear();

        // No obstacles, only an end point so TunnelRunner knows when the gap has passed
        _strategyEndPoint = new GameObject("StrategyEndPoint (Empty)");
        _strategyEndPoint.transform.position = new Vector3(
            spawnOrigin.x,
            spawnOrigin.y,
            spawnOrigin.z + _gapLength);
    }

    public override void MoveActiveGameObjects(Vector3 direction, float speed)
    {
        if (_strategyEndPoint != null)
        {
            _strategyEndPoint.transform.position += direction * speed * Time.deltaTime;
        }
    }

    public override void Cleanup()
    {
        if (_strategyEndPoint != null)
        {
            Object.Destroy(_strategyEndPoint);
            _strategyEndPoint = null;
        }
    }

    public override SpawnObstacleStrategy Clone()
    {
        return new EmptySpawnStrategy(_gapLength);
    }
}
