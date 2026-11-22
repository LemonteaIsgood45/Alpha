using UnityEngine;

[CreateAssetMenu(menuName = "Tunnel/Spawn/Random Behavior Step Angle", fileName = "RandomBehaviorStrategy")]
public class RandomBehaviorStepAngleSpawnConfigSO : SpawnStrategyConfigSO
{
    public ObstacleName obstacleName = ObstacleName.Obstacle_Straight_1;
    public TunnelPointData begin = new TunnelPointData { radius = 0.5f, zPosition = 0f };
    public TunnelPointData end = new TunnelPointData { radius = 0.5f, zPosition = 400f };
    public float radius = 7f;
    public float angleStep = 45f;
    public int numberOfObstacle = 15;
    public ObstacleBehaviorSetSO behaviors;
    public int minBehaviorCount = 1;
    public int maxBehaviorCount = 3;

    public override SpawnObstacleStrategy Create(SpawnContext ctx)
    {
        return new RandomBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: ctx.ConfigurableObstaclePool,
            obstacleName: obstacleName,
            begin: begin.ToTunnelPoint(),
            end: end.ToTunnelPoint(),
            radius: radius,
            angleStep: angleStep,
            numberOfObstacle: numberOfObstacle,
            behaviors: behaviors.Build(),
            minBehaviorCount: minBehaviorCount,
            maxBehaviorCount: maxBehaviorCount);
    }
}