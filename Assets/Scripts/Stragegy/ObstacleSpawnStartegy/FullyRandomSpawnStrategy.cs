using UnityEngine;

public class FullyRandomSpawnStrategy : SpawnObstacleStrategy
{
    public override TunnelPoint Begin { get; }
    public override TunnelPoint End { get; }
    public override float TunnelRadius { get; }

    private GameObject _strategyEndPoint;
    public override GameObject StrategyEndPoint => _strategyEndPoint;

    private ObjectPool _configurableObstaclePool;
    private ObstacleName[] _obstacleNames;

    private int _minObstacles, _maxObstacles;               // how many ConfigurableObstacle in the strategy
    private int _minPerSpawn, _maxPerSpawn;                  // obstacles inside each ConfigurableObstacle
    private float _minAngle, _maxAngle, _angleSnap;
    private float _zJitterFraction;                          // 0..0.5 of the z step
    private float _behaviorChance;
    private Vector2 _spinSpeedRange;                         // degrees/sec
    private Vector2 _oscillateSpeedRange;
    private Vector2 _oscillateAngleRange;

    public FullyRandomSpawnStrategy(
        ObjectPool configurableObstaclePool,
        ObstacleName[] obstacleNames,
        TunnelPoint begin,
        TunnelPoint end,
        float radius,
        int minObstacles = 3,
        int maxObstacles = 10,
        int minPerSpawn = 1,
        int maxPerSpawn = 3,
        float minAngle = 0f,
        float maxAngle = 360f,
        float angleSnap = 0f,
        float zJitterFraction = 0.25f,
        float behaviorChance = 0.3f,
        Vector2? spinSpeedRange = null,
        Vector2? oscillateSpeedRange = null,
        Vector2? oscillateAngleRange = null)
    {
        _configurableObstaclePool = configurableObstaclePool;
        _obstacleNames = obstacleNames;
        Begin = begin;
        End = end;
        TunnelRadius = radius;
        _minObstacles = minObstacles;
        _maxObstacles = maxObstacles;
        _minPerSpawn = minPerSpawn;
        _maxPerSpawn = maxPerSpawn;
        _minAngle = minAngle;
        _maxAngle = maxAngle;
        _angleSnap = angleSnap;
        _zJitterFraction = Mathf.Clamp(zJitterFraction, 0f, 0.5f);
        _behaviorChance = behaviorChance;
        _spinSpeedRange = spinSpeedRange ?? new Vector2(45f, 60f);
        _oscillateSpeedRange = oscillateSpeedRange ?? new Vector2(1f, 3f);
        _oscillateAngleRange = oscillateAngleRange ?? new Vector2(20f, 60f);
    }

    private float RandomAngle()
    {
        float angle = Random.Range(_minAngle, _maxAngle);
        if (_angleSnap > 0f) angle = Mathf.Round(angle / _angleSnap) * _angleSnap;
        return angle;
    }

    private ObstacleBehaviorConfig RandomBehavior()
    {
        if (Random.value > _behaviorChance) return null;

        if (Random.value < 0.5f)
        {
            return new SpinConfig
            {
                SpinSpeed = new Vector3(0, 0, Random.Range(_spinSpeedRange.x, _spinSpeedRange.y)),
                Direction = Random.value < 0.5f
                    ? SpinBehaviorDirection.Clockwise
                    : SpinBehaviorDirection.CounterClockwise
            };
        }

        return new OscillatingConfig
        {
            Speed = Random.Range(_oscillateSpeedRange.x, _oscillateSpeedRange.y),
            Angle = Random.Range(_oscillateAngleRange.x, _oscillateAngleRange.y)
        };
    }

    public override void ExecuteStrategy(Vector3 spawnOrigin)
    {
        ActiveGameObject.Clear();

        int count = Random.Range(Mathf.Max(1, _minObstacles), Mathf.Max(_minObstacles, _maxObstacles) + 1);
        float zPositionStep = (End.zPosition - Begin.zPosition) / count;

        for (int i = 0; i < count; i++)
        {
            GameObject obstacle = _configurableObstaclePool.GetObject();

            ObstacleName name = _obstacleNames[Random.Range(0, _obstacleNames.Length)];

            // Clamp to what this obstacle type supports, otherwise Initialize logs an error and bails
            int maxForName = ObstaclePoolManager.instance.GetMaxMultiCountByName(name);
            int perSpawn = Random.Range(Mathf.Max(1, _minPerSpawn), Mathf.Max(_minPerSpawn, _maxPerSpawn) + 1);
            perSpawn = Mathf.Clamp(perSpawn, 1, Mathf.Max(1, maxForName));

            if (obstacle.TryGetComponent<ConfigurableObstacle>(out var script))
            {
                script.Initialize(name, perSpawn, RandomBehavior());
            }

            float jitter = Random.Range(-_zJitterFraction, _zJitterFraction) * zPositionStep;
            obstacle.transform.position = new Vector3(
                spawnOrigin.x,
                spawnOrigin.y,
                spawnOrigin.z + Begin.zPosition + i * zPositionStep + jitter);

            obstacle.transform.localRotation = Quaternion.Euler(0, 0, RandomAngle());
            obstacle.SetActive(true);

            ActiveGameObject.Add(obstacle);
        }

        if (ActiveGameObject.Count > 0)
        {
            GameObject lastObstacle = ActiveGameObject[ActiveGameObject.Count - 1];
            _strategyEndPoint = new GameObject("StrategyEndPoint");
            _strategyEndPoint.transform.position = new Vector3(
                spawnOrigin.x,
                spawnOrigin.y,
                spawnOrigin.z + Begin.zPosition + count * zPositionStep);
            _strategyEndPoint.transform.SetParent(lastObstacle.transform, true);
        }
    }

    public override void MoveActiveGameObjects(Vector3 direction, float speed)
    {
        Vector3 moveDelta = direction * speed * Time.deltaTime;
        foreach (var obstacle in ActiveGameObject)
        {
            obstacle.transform.position += moveDelta;
        }
    }

    public override void Cleanup()
    {
        foreach (var obstacle in ActiveGameObject)
        {
            if (obstacle.TryGetComponent<ConfigurableObstacle>(out ConfigurableObstacle script))
            {
                script.ReturnObstacles();
            }
            _configurableObstaclePool.ReturnObject(obstacle);
        }

        ActiveGameObject.Clear();

        if (_strategyEndPoint != null)
        {
            Object.Destroy(_strategyEndPoint);
            _strategyEndPoint = null;
        }
    }

    public override SpawnObstacleStrategy Clone()
    {
        return new FullyRandomSpawnStrategy(
            _configurableObstaclePool, _obstacleNames, Begin, End, TunnelRadius,
            _minObstacles, _maxObstacles, _minPerSpawn, _maxPerSpawn,
            _minAngle, _maxAngle, _angleSnap, _zJitterFraction, _behaviorChance,
            _spinSpeedRange, _oscillateSpeedRange, _oscillateAngleRange);
    }
}
