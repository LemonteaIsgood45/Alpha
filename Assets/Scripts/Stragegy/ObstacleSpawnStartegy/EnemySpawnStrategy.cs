using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnStrategy : SpawnObstacleStrategy
{
    public override TunnelPoint Begin { get; }
    public override TunnelPoint End { get; }
    public override float TunnelRadius { get; }

    private GameObject _strategyEndPoint;
    public override GameObject StrategyEndPoint => _strategyEndPoint;

    private ObjectPool _enemyPool;
    private float _length;
    private float _enemyInterval;
    private Vector3 _enemyOffset;
    private float _attackInterval;

    private Vector3 _spawnOrigin;
    private float _distanceTravelled;
    private float _nextEnemyDistance;

    // Shared registry of every live enemy (owned by whoever created it)
    private readonly List<GameObject> _activeEnemies;

    // Only this strategy's enemies, with their attack timers
    private class EnemyEntry
    {
        public GameObject Object;
        public BaseEnemy Enemy;
        public float Timer;
    }
    private readonly List<EnemyEntry> _entries = new();

    public EnemySpawnStrategy(
        ObjectPool enemyPool,
        List<GameObject> activeEnemies,
        float length = 1000f,
        float enemyInterval = 400f,
        Vector3 enemyOffset = default,
        float attackInterval = 3f)
    {
        _enemyPool = enemyPool;
        _activeEnemies = activeEnemies;
        _length = length;
        _enemyInterval = Mathf.Max(1f, enemyInterval);
        _enemyOffset = enemyOffset;
        _attackInterval = Mathf.Max(0.1f, attackInterval);

        Begin = new TunnelPoint { angle = 0, radius = 0, zPosition = 0f };
        End = new TunnelPoint { angle = 0, radius = 0, zPosition = length };
        TunnelRadius = 0f;
    }

    public override void ExecuteStrategy(Vector3 spawnOrigin)
    {
        ActiveGameObject.Clear();
        _entries.Clear();

        _spawnOrigin = spawnOrigin;
        _distanceTravelled = 0f;
        _nextEnemyDistance = 0f;

        _strategyEndPoint = new GameObject("StrategyEndPoint (Enemy)");
        _strategyEndPoint.transform.position = new Vector3(
            spawnOrigin.x,
            spawnOrigin.y,
            spawnOrigin.z + _length);

        SpawnDueEnemies();
    }

    public override void MoveActiveGameObjects(Vector3 direction, float speed)
    {
        float dt = Time.deltaTime;
        float delta = speed * dt;

        if (_strategyEndPoint != null)
        {
            _strategyEndPoint.transform.position += direction * delta;
        }

        UpdateAttacks(dt);

        _distanceTravelled += delta;
        SpawnDueEnemies();
    }

    private void UpdateAttacks(float dt)
    {
        foreach (var entry in _entries)
        {
            if (entry.Enemy == null || !entry.Object.activeInHierarchy) continue;

            entry.Timer += dt;
            if (entry.Timer >= _attackInterval)
            {
                entry.Timer -= _attackInterval;
                entry.Enemy.Attack();
            }
        }
    }

    private void SpawnDueEnemies()
    {
        while (_nextEnemyDistance < _length && _distanceTravelled >= _nextEnemyDistance)
        {
            SpawnEnemy();
            _nextEnemyDistance += _enemyInterval;
        }
    }

    private void SpawnEnemy()
    {
        GameObject enemyObject = _enemyPool.GetObject();
        enemyObject.transform.position = _spawnOrigin + _enemyOffset;
        enemyObject.SetActive(true);

        if (enemyObject.TryGetComponent<BaseEnemy>(out var enemy))
        {
            _activeEnemies.Add(enemyObject);
            _entries.Add(new EnemyEntry { Object = enemyObject, Enemy = enemy, Timer = 0f });
        }
        else
        {
            Debug.LogError($"Enemy pool object {enemyObject.name} has no BaseEnemy component");
        }
    }

    public override void Cleanup()
    {
        if (_strategyEndPoint != null)
        {
            Object.Destroy(_strategyEndPoint);
            _strategyEndPoint = null;
        }

        var snapshot = _entries.ToArray();
        _entries.Clear();

        foreach (var entry in snapshot)
        {
            if (entry.Enemy == null || !entry.Object.activeInHierarchy) continue;

            try
            {
                entry.Enemy.SelfDestruct();
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
            }
        }
    }

    public override SpawnObstacleStrategy Clone()
    {
        return new EnemySpawnStrategy(_enemyPool, _activeEnemies, _length, _enemyInterval, _enemyOffset, _attackInterval);
    }
}