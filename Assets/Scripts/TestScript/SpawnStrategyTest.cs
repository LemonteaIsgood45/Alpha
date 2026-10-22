using UnityEngine;

public class SpawnStrategyTest : MonoBehaviour
{
    SpawnObstacleStrategy _strategy;

    public ObjectPool _configurableObstacles;

    void Start()
    {
        _strategy = new StandardSpiralSpawnStrategy(_configurableObstacles, ObstacleName.Obstacle_Straight_1, new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f}, new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 100 }, 20, 10, 1);
        _strategy.ExecuteStrategy(new Vector3(0, 0, 0));
    }
}
