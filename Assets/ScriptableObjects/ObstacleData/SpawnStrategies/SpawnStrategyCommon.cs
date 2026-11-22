using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnContext
{
    public ObjectPool ConfigurableObstaclePool;
    public ObjectPool EnemyPool;
    public List<GameObject> ActiveEnemies;
    public float AttackInterval;
}

[Serializable]
public struct TunnelPointData
{
    public float angle;
    public float radius;
    public float zPosition;

    public TunnelPoint ToTunnelPoint() => new TunnelPoint
    {
        angle = angle,
        radius = radius,
        zPosition = zPosition
    };
}

public abstract class SpawnStrategyConfigSO : ScriptableObject
{
    public abstract SpawnObstacleStrategy Create(SpawnContext ctx);
}