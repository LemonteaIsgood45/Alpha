using UnityEngine;
using System.Collections.Generic;

public struct TunnelPoint
{
    [Range(0, 360)] public float angle;
    [Range(0f, 1f)] public float radius;
    public float zPosition;
}

public abstract class SpawnObstacleStrategy
{
    public abstract TunnelPoint Begin { get; }
    public abstract TunnelPoint End { get; }
    public abstract float TunnelRadius { get; }
    public abstract GameObject StrategyEndPoint { get; }
    public List<GameObject> ActiveGameObject { get; protected set; } = new List<GameObject>();

    public abstract void ExecuteStrategy(Vector3 spawnOrigin);
    public abstract void MoveActiveGameObjects(Vector3 direction, float speed);
    public abstract void Cleanup();
    public abstract SpawnObstacleStrategy Clone();

    public Vector3 CylindricalToLocal(TunnelPoint tp)
    {
        float rad = tp.angle * Mathf.Deg2Rad;
        float actualRadius = tp.radius * TunnelRadius;

        float x = Mathf.Cos(rad) * actualRadius;
        float y = Mathf.Sin(rad) * actualRadius;
        return new Vector3(x, y, tp.zPosition);
    }

}
