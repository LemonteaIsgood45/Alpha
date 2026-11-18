using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TunnelRunner : MonoBehaviour
{
    [Header("ObjectPool Ref")]
    [SerializeField] private ObjectPool _tunnelPool;
    [SerializeField] private ObjectPool _configurableObstaclePool;
    [SerializeField] private ObjectPool _enemyPool;
    [SerializeField] private ObjectPool _shieldCollectiblePool;
    [SerializeField] private ObjectPool _healthCollectiblePool;
    [SerializeField] private ObjectPool _coinCollectiblePool;
    [SerializeField] private ObjectPool _multiplierCollectiblePool;

    [Header("Parameters")]
    [SerializeField] private int _maxWaitingObstacleSpawnStrategy = 5;
    [SerializeField] private float _speed = 50f;
    [SerializeField] private Transform _spawnPoint;
    private List<GameObject> tunnels = new();
    private List<GameObject> _activeEnemies = new();

    [Header("Event channels")]
    [SerializeField] private GameObjectEventChannelSO _onDeathChannel;
    [SerializeField] private GameObjectEventChannelSO _onReturnShieldCollectible;
    [SerializeField] private GameObjectEventChannelSO _onReturnHealthCollectible;
    [SerializeField] private GameObjectEventChannelSO _onReturnCoinCollectible;
    [SerializeField] private GameObjectEventChannelSO _onReturnMultiplierCollectible;

    [Header("Collectible Spawn (Health / Shield / Multiplier)")]
    [SerializeField] private Vector3 _collectibleSpawnCenter = new Vector3(0, 0, 200);
    [SerializeField] private float _collectibleSpawnRadius = 8f;
    [SerializeField] private float _minCollectibleInterval = 3f;
    [SerializeField] private float _maxCollectibleInterval = 8f;

    [Header("Coin Spawn")]
    [SerializeField] private float _minCoinInterval = 4f;
    [SerializeField] private float _maxCoinInterval = 10f;
    [SerializeField] private int _minCoinCount = 6;
    [SerializeField] private int _maxCoinCount = 12;
    [SerializeField] private float _coinSpacing = 10f;
    [SerializeField] private float _zigZagAmplitude = 3f;
    [SerializeField] private float _curveAmplitude = 4f;

    [Header("Difficulty")]
    [SerializeField] private float _minDifficulty = 0.5f;
    [SerializeField] private float _maxDifficulty = 1.25f;
    [Tooltip("Score at which difficulty reaches max and stops increasing")]
    [SerializeField] private float _maxDifficultyScore = 30000f;
    [SerializeField] private AnimationCurve _difficultyCurve = AnimationCurve.Linear(0, 0, 1, 1);
    [Tooltip("0 = speed never changes, 1 = speed scales fully with difficulty")]
    [SerializeField, Range(0f, 1f)] private float _speedInfluence = 0.5f;
    [Tooltip("Strategies are rebuilt each time difficulty moves by this much")]
    [SerializeField] private float _difficultyStep = 0.05f;
    [SerializeField] private float _maxDifficultyChangePerSecond = 0.02f;
    [SerializeField] private float _easyAttackInterval = 3f;
    [SerializeField] private float _hardAttackInterval = 2f;

    private float _difficulty = 1f;
    private int _appliedTier = int.MinValue;

    private float CurrentSpeed => _speed * Mathf.Lerp(1f, _difficulty, _speedInfluence);
    private float CurrentAttackInterval =>
    Mathf.Lerp(_easyAttackInterval, _hardAttackInterval,
               Mathf.InverseLerp(_minDifficulty, _maxDifficulty, _difficulty));

    private enum CoinPattern { Line, ZigZag, Curve }

    private class ActiveCollectible
    {
        public GameObject Obj;
        public ObjectPool Pool;
    }
    private readonly List<ActiveCollectible> _activeCollectibles = new();

    //z - axis
    float recycleThreshold = -100f;
    float tunnelLength = 99;

    private List<SpawnObstacleStrategy> _obstacleSpawnStrategies = new();
    private Queue<SpawnObstacleStrategy> _waitingObstacleSpawnStrategies = new();
    private List<SpawnObstacleStrategy> _activeObstacleSpawnStrategies = new();
    GameObject LastTunnel;
    float maxSpawn;

    private void Awake()
    {
        maxSpawn = (GameManager.instance.totalTunnelSectionLoaded - 1) * tunnelLength;
        for (int i = 0; i < GameManager.instance.totalTunnelSectionLoaded; i++)
        {
            GameObject tunnel = _tunnelPool.GetObject();
            tunnel.transform.position = transform.position + new Vector3(0, 0, tunnelLength) * i;
            tunnel.transform.localScale = transform.localScale;
            tunnel.SetActive(true);
            tunnels.Add(tunnel);
        }

        LastTunnel = tunnels[tunnels.Count - 1];
    }

    private void OnEnable()
    {
        if (_onDeathChannel != null)
        {
            _onDeathChannel.OnEventRaised += RemoveDeathEnemy;
        }

        if (_onReturnCoinCollectible != null)
        {
            _onReturnCoinCollectible.OnEventRaised += ReturnCoinCollectible;
        }

        if (_onReturnHealthCollectible != null)
        {
            _onReturnHealthCollectible.OnEventRaised += ReturnHealthCollectible;
        }

        if (_onReturnMultiplierCollectible != null)
        {
            _onReturnMultiplierCollectible.OnEventRaised += ReturnMultiplierCollectible;
        }

        if (_onReturnShieldCollectible != null)
        {
            _onReturnShieldCollectible.OnEventRaised += ReturnShieldCollectible;
        }
    }

    private void OnDisable()
    {
        if (_onDeathChannel != null)
        {
            _onDeathChannel.OnEventRaised -= RemoveDeathEnemy;
        }

        if (_onReturnCoinCollectible != null)
        {
            _onReturnCoinCollectible.OnEventRaised -= ReturnCoinCollectible;
        }

        if (_onReturnHealthCollectible != null)
        {
            _onReturnHealthCollectible.OnEventRaised -= ReturnHealthCollectible;
        }

        if (_onReturnMultiplierCollectible != null)
        {
            _onReturnMultiplierCollectible.OnEventRaised -= ReturnMultiplierCollectible;
        }

        if (_onReturnShieldCollectible != null)
        {
            _onReturnShieldCollectible.OnEventRaised -= ReturnShieldCollectible;
        }
    }

    private void Start()
    {
        _difficulty = ComputeTargetDifficulty();
        _appliedTier = Mathf.RoundToInt(_difficulty / _difficultyStep);
        RebuildStrategies();
        StartCoroutine(ProcessRulePipeline());
        StartCoroutine(SpawnCollectibleRoutine());
        StartCoroutine(SpawnCoinRoutine());
        if (_spawnPoint != null)
        {
            ExecuteObstacleSpawnStrategy(_spawnPoint.position);
        }
        else
        {
            ExecuteObstacleSpawnStrategy(new Vector3(0, 0, 400));
        }
    }

    #region Coroutines
    private IEnumerator ProcessRulePipeline()
    {
        // Change this while condition later!!!
        while (true)
        {
            if (_waitingObstacleSpawnStrategies.Count < _maxWaitingObstacleSpawnStrategy)
            {
                SpawnObstacleStrategy strategy = _obstacleSpawnStrategies[UnityEngine.Random.Range(0, _obstacleSpawnStrategies.Count)];
                _waitingObstacleSpawnStrategies.Enqueue(strategy.Clone());
            }
            yield return new WaitForEndOfFrame();
        }
    }

    private IEnumerator SpawnCollectibleRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(_minCollectibleInterval, _maxCollectibleInterval) * _difficulty);

            ObjectPool pool;
            switch (Random.Range(0, 3))
            {
                case 0: pool = _healthCollectiblePool; break;
                case 1: pool = _shieldCollectiblePool; break;
                default: pool = _multiplierCollectiblePool; break;
            }

            Vector2 p = Random.insideUnitCircle * _collectibleSpawnRadius;
            Vector3 pos = new Vector3(
                _collectibleSpawnCenter.x + p.x,
                _collectibleSpawnCenter.y + p.y,
                _collectibleSpawnCenter.z);

            SpawnCollectible(pool, pos);
        }
    }

    private IEnumerator SpawnCoinRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(_minCoinInterval, _maxCoinInterval));
            SpawnCoinPattern((CoinPattern)Random.Range(0, 3));
        }
    }

    #endregion

    private void SpawnCoinPattern(CoinPattern pattern)
    {
        int count = Random.Range(_minCoinCount, _maxCoinCount + 1);
        float radius = _collectibleSpawnRadius;

        Vector2 lateral = Random.insideUnitCircle;
        lateral = lateral.sqrMagnitude < 0.0001f ? Vector2.right : lateral.normalized;

        float amp = pattern == CoinPattern.ZigZag ? _zigZagAmplitude
                  : pattern == CoinPattern.Curve ? _curveAmplitude : 0f;
        Vector2 basePos = Random.insideUnitCircle * Mathf.Max(0f, radius - amp);

        for (int i = 0; i < count; i++)
        {
            float t = count > 1 ? i / (float)(count - 1) : 0f;
            float offset = 0f;

            switch (pattern)
            {
                case CoinPattern.ZigZag:
                    offset = Mathf.PingPong(i, 2f) - 1f;
                    offset *= _zigZagAmplitude;
                    break;
                case CoinPattern.Curve:
                    offset = Mathf.Sin(t * Mathf.PI * 2f) * _curveAmplitude;
                    break;
            }

            Vector2 xy = Vector2.ClampMagnitude(basePos + lateral * offset, radius);
            Vector3 pos = new Vector3(
                _collectibleSpawnCenter.x + xy.x,
                _collectibleSpawnCenter.y + xy.y,
                _collectibleSpawnCenter.z + i * _coinSpacing);

            SpawnCollectible(_coinCollectiblePool, pos);
        }
    }

    private void SpawnCollectible(ObjectPool pool, Vector3 position)
    {
        if (pool == null) return;

        GameObject obj = pool.GetObject();
        obj.transform.position = position;
        obj.SetActive(true);
        _activeCollectibles.Add(new ActiveCollectible { Obj = obj, Pool = pool });
    }

    private void ReleaseCollectible(GameObject obj, ObjectPool pool)
    {
        for (int i = _activeCollectibles.Count - 1; i >= 0; i--)
        {
            if (_activeCollectibles[i].Obj == obj)
            {
                _activeCollectibles.RemoveAt(i);
                break;
            }
        }
        pool.ReturnObject(obj);
        obj.SetActive(false);
    }

    #region Strategy Initialize
    private void InitSpawnStrategy()
    {
        // StandardSpiralSpawnStrategy
        InitStandardSpiralSpawnStrategy();

        // StepAngleSpawnStrategy
        InitStepAngleSpawnStrategy();

        // RandomBehaviorStepAngleSpawnStrategy
        InitRandomBehaviorStepAngleSpawnStrategy();

        // AllBehaviorStepAngleSpawnStrategy
        InitAllBehaviorStepAngleSpawnStrategy();

        // FullyRandomSpawnStrategy
        InitFullyRandomSpawnStrategy();

        // EnemySpawnStrategy
        InitEnemySpawnStrategy();
    }

    private void InitStandardSpiralSpawnStrategy()
    {
        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: true
        ));

        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Bow_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: true
        ));

        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_2,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: true
        ));

        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Triangle_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: true
        ));

        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: false
        ));

        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Bow_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: false
        ));

        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_2,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: false
        ));

        _obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Triangle_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 200 },
            radius: 7,
            numberOfObstacle: 5,
            loops: 2,
            clockwise: false
        ));
    }

    private void InitStepAngleSpawnStrategy()
    {
        _obstacleSpawnStrategies.Add(new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Bow_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 180,
            numberOfObstacle: 10
        ));

        _obstacleSpawnStrategies.Add(new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Bow_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 90,
            numberOfObstacle: 15
        ));

        _obstacleSpawnStrategies.Add(new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 90,
            numberOfObstacle: 10,
            obstaclesPerSpawn: 2
        ));

        _obstacleSpawnStrategies.Add(new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_2,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10
        ));

        _obstacleSpawnStrategies.Add(new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Triangle_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10,
            obstaclesPerSpawn: 2
        ));

        _obstacleSpawnStrategies.Add(new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Triangle_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10,
            obstaclesPerSpawn: 3
        ));

        _obstacleSpawnStrategies.Add(new StepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Triangle_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10,
            obstaclesPerSpawn: 4
        ));
    }

    private void InitRandomBehaviorStepAngleSpawnStrategy()
    {
        var behaviors = new ObstacleBehaviorConfig[]
        {
            new SpinConfig { SpinSpeed = new Vector3(0, 0, 90f), Direction = SpinBehaviorDirection.Clockwise },
            new SpinConfig { SpinSpeed = new Vector3(0, 0, 60f), Direction = SpinBehaviorDirection.CounterClockwise },
            new OscillatingConfig { Speed = 2f, Angle = 45f }
        };

        _obstacleSpawnStrategies.Add(new RandomBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 15,
            behaviors: behaviors,
            minBehaviorCount: 1,
            maxBehaviorCount: 3
        ));

        _obstacleSpawnStrategies.Add(new RandomBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_2,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 15,
            behaviors: behaviors,
            minBehaviorCount: 1,
            maxBehaviorCount: 3
        ));

        _obstacleSpawnStrategies.Add(new RandomBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Bow_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 90,
            numberOfObstacle: 15,
            behaviors: behaviors,
            minBehaviorCount: 1,
            maxBehaviorCount: 3
        ));

        _obstacleSpawnStrategies.Add(new RandomBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Triangle_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 90,
            numberOfObstacle: 15,
            behaviors: behaviors,
            minBehaviorCount: 1,
            maxBehaviorCount: 3
        ));
    }

    private void InitAllBehaviorStepAngleSpawnStrategy()
    {
        var behaviors = new ObstacleBehaviorConfig[]
        {
            new SpinConfig { SpinSpeed = new Vector3(0, 0, 90f), Direction = SpinBehaviorDirection.Clockwise },
            new SpinConfig { SpinSpeed = new Vector3(0, 0, 60f), Direction = SpinBehaviorDirection.CounterClockwise },
            new OscillatingConfig { Speed = 2f, Angle = 45f }
        };

        _obstacleSpawnStrategies.Add(new AllBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10,
            behaviors: behaviors
        ));

        _obstacleSpawnStrategies.Add(new AllBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Bow_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10,
            behaviors: behaviors
        ));

        _obstacleSpawnStrategies.Add(new AllBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Straight_2,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10,
            behaviors: behaviors
        ));

        _obstacleSpawnStrategies.Add(new AllBehaviorStepAngleSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleName: ObstacleName.Obstacle_Triangle_1,
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            angleStep: 45,
            numberOfObstacle: 10,
            behaviors: behaviors
        ));
    }

    private void InitFullyRandomSpawnStrategy()
    {
        _obstacleSpawnStrategies.Add(new FullyRandomSpawnStrategy(
            configurableObstaclePool: _configurableObstaclePool,
            obstacleNames: new[] { ObstacleName.Obstacle_Straight_1, ObstacleName.Obstacle_Bow_1, ObstacleName.Obstacle_Straight_2, ObstacleName.Obstacle_Triangle_1 },
            begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
            end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 400 },
            radius: 7,
            minObstacles: 10,
            maxObstacles: 14,
            minPerSpawn: 1,
            maxPerSpawn: 4,
            angleSnap: 15,
            behaviorChance: 0.3f
        ));
    }

    private void InitEnemySpawnStrategy()
    {
        _obstacleSpawnStrategies.Add(new EnemySpawnStrategy(
            enemyPool: _enemyPool,
            activeEnemies: _activeEnemies, 
            length: 3000f,
            enemyInterval: 400f,
            attackInterval: CurrentAttackInterval
        ));
    }
    #endregion

    private void ExecuteObstacleSpawnStrategy(Vector3 spawnOrigin)
    {
        if (_waitingObstacleSpawnStrategies.Count > 0)
        {
            SpawnObstacleStrategy strategy = _waitingObstacleSpawnStrategies.Dequeue();
            _activeObstacleSpawnStrategies.Add(strategy);
            strategy.ExecuteStrategy(spawnOrigin);
        }
    }

    private void Update()
    {
        UpdateDifficulty();
        float moveDistance = CurrentSpeed * Time.deltaTime;

        for (int i = 0; i < tunnels.Count; i++)
        {
            tunnels[i].transform.Translate(Vector3.back * moveDistance, Space.World);

            if (tunnels[i].transform.position.z <= recycleThreshold)
            {
                RecycleTunnel(tunnels[i]);
            }
        }

        Vector3 spawnPos = _spawnPoint != null ? _spawnPoint.position : new Vector3(0, 0, 400);

        if (_activeObstacleSpawnStrategies.Count == 0)
        {
            ExecuteObstacleSpawnStrategy(spawnPos);
        }
        else
        {
            if (_activeObstacleSpawnStrategies[_activeObstacleSpawnStrategies.Count - 1].StrategyEndPoint.transform.position.z <= spawnPos.z)
            {
                ExecuteObstacleSpawnStrategy(spawnPos);
            }
        }
    }

    private void FixedUpdate()
    {
        for (int i = _activeObstacleSpawnStrategies.Count - 1; i >= 0; i--)
        {
            var strategy = _activeObstacleSpawnStrategies[i];

            strategy.MoveActiveGameObjects(Vector3.back, CurrentSpeed);

            if (strategy.StrategyEndPoint.transform.position.z <= recycleThreshold)
            {
                strategy.Cleanup();
                _activeObstacleSpawnStrategies.RemoveAt(i);
            }
        }
        float moveDistance = CurrentSpeed * Time.fixedDeltaTime;
        for (int i = _activeCollectibles.Count - 1; i >= 0; i--)
        {
            var c = _activeCollectibles[i];

            if (c.Obj == null || !c.Obj.activeSelf)
            {
                _activeCollectibles.RemoveAt(i);
                continue;
            }

            c.Obj.transform.Translate(Vector3.back * moveDistance, Space.World);

            if (c.Obj.transform.position.z <= recycleThreshold)
            {
                _activeCollectibles.RemoveAt(i);
                c.Pool.ReturnObject(c.Obj);
                c.Obj.SetActive(false);
            }
        }
    }

    void RecycleTunnel(GameObject tunnel)
    {
        float highestZ = LastTunnel.transform.position.z;
        tunnel.transform.position = new Vector3(0, 0, highestZ + tunnelLength);
        LastTunnel = tunnel;
    }

    private void RemoveDeathEnemy(GameObject gameObject)
    {
        int index = _activeEnemies.FindIndex(item => item == gameObject);

        if (index != -1)
        {
            _activeEnemies.RemoveAt(index);
            Debug.Log("Remove");
            _enemyPool.ReturnObject(gameObject);
            gameObject.SetActive(false);
        }
    }
    private void ReturnHealthCollectible(GameObject gameObject) => ReleaseCollectible(gameObject, _healthCollectiblePool);
    private void ReturnShieldCollectible(GameObject gameObject) => ReleaseCollectible(gameObject, _shieldCollectiblePool);
    private void ReturnCoinCollectible(GameObject gameObject) => ReleaseCollectible(gameObject, _coinCollectiblePool);
    private void ReturnMultiplierCollectible(GameObject gameObject) => ReleaseCollectible(gameObject, _multiplierCollectiblePool);

    private float ComputeTargetDifficulty()
    {
        float score = ScoreManager.instance != null ? ScoreManager.instance.GetScore() : 0f;
        float t = Mathf.Clamp01(score / _maxDifficultyScore);
        return Mathf.Lerp(_minDifficulty, _maxDifficulty, _difficultyCurve.Evaluate(t));
    }

    private void UpdateDifficulty()
    {
        _difficulty = Mathf.MoveTowards(_difficulty, ComputeTargetDifficulty(),
                                        _maxDifficultyChangePerSecond * Time.deltaTime);

        int tier = Mathf.RoundToInt(_difficulty / _difficultyStep);
        if (tier != _appliedTier)
        {
            _appliedTier = tier;
            RebuildStrategies();
        }
    }

    private void RebuildStrategies()
    {
        _obstacleSpawnStrategies.Clear();
        _waitingObstacleSpawnStrategies.Clear();
        InitSpawnStrategy();
    }

    private int Scale(int count) => Mathf.Max(1, Mathf.RoundToInt(count * _difficulty));
}
