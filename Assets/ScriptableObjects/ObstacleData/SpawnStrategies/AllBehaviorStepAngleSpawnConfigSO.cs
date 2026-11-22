using UnityEngine;

[CreateAssetMenu(menuName = "Tunnel/Spawn/All Behavior Step Angle", fileName = "AllBehaviorStrategy")]
public class AllBehaviorStepAngleSpawnConfigSO : SpawnStrategyConfigSO
{
    public ObstacleName obstacleName = ObstacleName.Obstacle_Straight_1;
    public TunnelPointData begin = new TunnelPointData { radius = 0.5f, zPosition = 0f };
    public TunnelPointData end = new TunnelPointData { radius = 0.5f, zPosition = 400f };
    public float radius = 7f;
    public float angleStep = 45f;
    public int numberOfObstacle = 10;
    public ObstacleBehaviorSetSO behaviors;

    public override SpawnObstacleStrategy Create(SpawnContext ctx)
    {
        return new AllBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: ctx.ConfigurableObstaclePool,
            obstacleName: obstacleName,
            begin: begin.ToTunnelPoint(),
            end: end.ToTunnelPoint(),
            radius: radius,
            angleStep: angleStep,
            numberOfObstacle: numberOfObstacle,
            behaviors: behaviors.Build());
    }
}