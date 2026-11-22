using UnityEngine;

[CreateAssetMenu(menuName = "Tunnel/Spawn/Step Angle", fileName = "StepAngleStrategy")]
public class StepAngleSpawnConfigSO : SpawnStrategyConfigSO
{
    public ObstacleName obstacleName = ObstacleName.Obstacle_Bow_1;
    public TunnelPointData begin = new TunnelPointData { radius = 0.5f, zPosition = 0f };
    public TunnelPointData end = new TunnelPointData { radius = 0.5f, zPosition = 400f };
    public float radius = 7f;
    public float angleStep = 90f;
    public int numberOfObstacle = 10;
    [Min(1)] public int obstaclesPerSpawn = 1;

    public override SpawnObstacleStrategy Create(SpawnContext ctx)
    {
        return new StepAngleSpawnStrategy(
            configurableObstaclePool: ctx.ConfigurableObstaclePool,
            obstacleName: obstacleName,
            begin: begin.ToTunnelPoint(),
            end: end.ToTunnelPoint(),
            radius: radius,
            angleStep: angleStep,
            numberOfObstacle: numberOfObstacle,
            obstaclesPerSpawn: obstaclesPerSpawn);
    }
}