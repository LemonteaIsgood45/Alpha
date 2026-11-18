using UnityEngine;

public class RandomBehaviorStepAngleSpawnStrategy : BehaviorStepAngleSpawnStrategyBase
{
    private int _minBehaviorCount;
    private int _maxBehaviorCount;

    public RandomBehaviorStepAngleSpawnStrategy(
        ObjectPool configurableObstaclePool,
        ObstacleName obstacleName,
        TunnelPoint begin,
        TunnelPoint end,
        float radius,
        float angleStep,
        int numberOfObstacle,
        ObstacleBehaviorConfig[] behaviors,
        int minBehaviorCount,
        int maxBehaviorCount,
        int obstaclesPerSpawn = 1)
        : base(configurableObstaclePool, obstacleName, begin, end, radius,
               angleStep, numberOfObstacle, behaviors, obstaclesPerSpawn)
    {
        _minBehaviorCount = minBehaviorCount;
        _maxBehaviorCount = maxBehaviorCount;
    }

    protected override bool[] BuildBehaviorMask(int total)
    {
        bool[] mask = new bool[total];

        int min = Mathf.Clamp(_minBehaviorCount, 0, total);
        int max = Mathf.Clamp(_maxBehaviorCount, min, total);
        int count = Random.Range(min, max + 1); // max is inclusive here

        int[] indices = new int[total];
        for (int i = 0; i < total; i++) indices[i] = i;

        for (int i = 0; i < count; i++)
        {
            int j = Random.Range(i, total);
            (indices[i], indices[j]) = (indices[j], indices[i]);
            mask[indices[i]] = true;
        }

        return mask;
    }

    public override SpawnObstacleStrategy Clone()
    {
        return new RandomBehaviorStepAngleSpawnStrategy(
            _configurableObstaclePool, _obstacleName, Begin, End, TunnelRadius,
            _angleStep, _numberOfObstacle, _behaviors,
            _minBehaviorCount, _maxBehaviorCount, _obstaclesPerSpawn);
    }
}