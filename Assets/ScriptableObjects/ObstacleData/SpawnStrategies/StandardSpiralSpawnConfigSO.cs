using UnityEngine;

[CreateAssetMenu(menuName = "Tunnel/Spawn/Standard Spiral", fileName = "SpiralStrategy")]
public class StandardSpiralSpawnConfigSO : SpawnStrategyConfigSO
{
    public ObstacleName obstacleName = ObstacleName.Obstacle_Straight_1;
    public TunnelPointData begin = new TunnelPointData { radius = 0.5f, zPosition = 0f };
    public TunnelPointData end = new TunnelPointData { radius = 0.5f, zPosition = 200f };
    public float radius = 7f;
    public int numberOfObstacle = 5;
    public int loops = 2;
    public bool clockwise = true;

    public override SpawnObstacleStrategy Create(SpawnContext ctx)
    {
        return new StandardSpiralSpawnStrategy(
            configurableObstaclePool: ctx.ConfigurableObstaclePool,
            obstacleName: obstacleName,
            begin: begin.ToTunnelPoint(),
            end: end.ToTunnelPoint(),
            radius: radius,
            numberOfObstacle: numberOfObstacle,
            loops: loops,
            clockwise: clockwise);
    }
}