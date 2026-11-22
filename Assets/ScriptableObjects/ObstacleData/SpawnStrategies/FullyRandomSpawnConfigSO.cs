using UnityEngine;

[CreateAssetMenu(menuName = "Tunnel/Spawn/Fully Random", fileName = "FullyRandomStrategy")]
public class FullyRandomSpawnConfigSO : SpawnStrategyConfigSO
{
    public ObstacleName[] obstacleNames =
    {
        ObstacleName.Obstacle_Straight_1,
        ObstacleName.Obstacle_Bow_1,
        ObstacleName.Obstacle_Straight_2,
        ObstacleName.Obstacle_Triangle_1
    };
    public TunnelPointData begin = new TunnelPointData { radius = 0.5f, zPosition = 0f };
    public TunnelPointData end = new TunnelPointData { radius = 0.5f, zPosition = 400f };
    public float radius = 7f;
    public int minObstacles = 10;
    public int maxObstacles = 14;
    public int minPerSpawn = 1;
    public int maxPerSpawn = 4;
    public float angleSnap = 15f;
    [Range(0f, 1f)] public float behaviorChance = 0.3f;

    public override SpawnObstacleStrategy Create(SpawnContext ctx)
    {
        return new FullyRandomSpawnStrategy(
            configurableObstaclePool: ctx.ConfigurableObstaclePool,
            obstacleNames: obstacleNames,
            begin: begin.ToTunnelPoint(),
            end: end.ToTunnelPoint(),
            radius: radius,
            minObstacles: minObstacles,
            maxObstacles: maxObstacles,
            minPerSpawn: minPerSpawn,
            maxPerSpawn: maxPerSpawn,
            angleSnap: angleSnap,
            behaviorChance: behaviorChance);
    }
}