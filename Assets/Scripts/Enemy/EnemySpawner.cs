using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public enum EnemyType
{
    BASIC,
}

public enum SpawnType
{
    REGION
}

[System.Serializable]
public class SpawnRequest
{
    public EnemyType enemyType;
    public SpawnType spawnType;

    // Constructor
    public SpawnRequest(EnemyType type, SpawnType spawnPoint = SpawnType.REGION)
    {
        enemyType = type;
        spawnType = spawnPoint;
    }
}

[System.Serializable]
public struct EnemyPoolData
{
    public EnemyType type;
    public ObjectPool pool;
}

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannelSO _onDeathChannel;
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private int _maxEnemyAmount = 10;
    [SerializeField] private float _spawnInterval = 5f;
    [SerializeField] private int _maxEnemyInQueue = 10;

    private List<(GameObject enemy, EnemyType type)> _activeEnemies = new List<(GameObject, EnemyType)>();
    private Queue<SpawnRequest> spawnQueue = new Queue<SpawnRequest>();
    public List<EnemyPoolData> enemyPrefabDatas;
    private Dictionary<EnemyType, ObjectPool> _prefabLookup;
    private float _processTimer;

    private void OnEnable()
    {
        _onDeathChannel.OnEventRaised += RemoveDeathEnemy;
    }

    private void OnDisable()
    {
        _onDeathChannel.OnEventRaised -= RemoveDeathEnemy;
    }

    void Start()
    {
        _prefabLookup = new Dictionary<EnemyType, ObjectPool>();
        foreach (var data in enemyPrefabDatas)
        {
            if (!_prefabLookup.ContainsKey(data.type))
            {
                _prefabLookup.Add(data.type, data.pool);
            }
        }

        StartCoroutine(RequestRoutine());
    }

    void Update()
    {
        _processTimer += Time.deltaTime;
        if (_processTimer >= _spawnInterval)
        {
            _processTimer = 0f;
            ProcessQueue();
        }
    }

    void ProcessQueue()
    {
        if (spawnQueue.Count == 0) return;
        if (_activeEnemies.Count >= _maxEnemyAmount) return;

        SpawnRequest request = spawnQueue.Dequeue();

        SpawnEnemy(request);
    }

    private IEnumerator RequestRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnInterval);
            
            if (spawnQueue.Count < _maxEnemyInQueue)
            {
                EnemyType randomType = (EnemyType)Random.Range(0, System.Enum.GetValues(typeof(EnemyType)).Length);

                SpawnRequest newReq = new SpawnRequest(randomType);
                spawnQueue.Enqueue(newReq);
                Debug.Log($"Queued request for: {randomType}. Queue size: {spawnQueue.Count}");
            }
        }
    }

    void SpawnEnemy(SpawnRequest request)
    {
        if (!_prefabLookup.ContainsKey(request.enemyType))
        {
            Debug.LogError($"No prefab found for enemy type: {request.enemyType}");
            return;
        }

        GameObject spawnedEnemy = _prefabLookup[request.enemyType].GetObject();

        Vector3 position;
        Quaternion rotation = Quaternion.LookRotation(-Vector3.forward);
        switch (request.spawnType)
        {
            case SpawnType.REGION:
                position = new Vector3(Random.Range(-20, 20), Random.Range(-20, 20), 400);
                break;
            
            default:
                position = new Vector3(Random.Range(-20, 20), Random.Range(-20, 20), 400);
                break;
        }
        spawnedEnemy.transform.position = position;
        spawnedEnemy.transform.rotation = rotation;

        spawnedEnemy.SetActive(true);

        _activeEnemies.Add((spawnedEnemy, request.enemyType));
    }


    private void RemoveDeathEnemy(GameObject gameObject)
    {
        int index = _activeEnemies.FindIndex(item => item.enemy == gameObject);

        if (index != -1)
        {
            EnemyType enemyType = _activeEnemies[index].type;

            _activeEnemies.RemoveAt(index);

            if (_prefabLookup.TryGetValue(enemyType, out ObjectPool pool))
            {
                pool.ReturnObject(gameObject);
                gameObject.SetActive(false);
            }
        }
    }
}
