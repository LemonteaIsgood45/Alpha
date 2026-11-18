using UnityEngine;

public class AllBehaviorStepAngleSpawnStrategy : BehaviorStepAngleSpawnStrategyBase
{
    public AllBehaviorStepAngleSpawnStrategy(
        ObjectPool configurableObstaclePool,
        ObstacleName obstacleName,
        TunnelPoint begin,
        TunnelPoint end,
        float radius,
        float angleStep,
        int numberOfObstacle,
        ObstacleBehaviorConfig[] behaviors,
        int obstaclesPerSpawn = 1)
        : base(configurableObstaclePool, obstacleName, begin, end, radius,
               angleStep, numberOfObstacle, behaviors, obstaclesPerSpawn)
    {
    }

    protected override bool[] BuildBehaviorMask(int total)
    {
        bool[] mask = new bool[total];
        for (int i = 0; i < total; i++) mask[i] = true;
        return mask;
    }

    public override SpawnObstacleStrategy Clone()
    {
        return new AllBehaviorStepAngleSpawnStrategy(
            _configurableObstaclePool, _obstacleName, Begin, End, TunnelRadius,
            _angleStep, _numberOfObstacle, _behaviors, _obstaclesPerSpawn);
    }
}