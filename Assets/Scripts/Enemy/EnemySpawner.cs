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
public struct EnemyPrefabData
{
    public EnemyType type;
    public GameObject prefab;
}

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannelSO _onDeathChannel;
    [SerializeField] private int _maxEnemyAmount = 10;
    [SerializeField] private float _spawnInterval = 5f;
    [SerializeField] private int _maxEnemyInQueue = 10;

    private List<GameObject> _activeEnemies = new List<GameObject>();
    private Queue<SpawnRequest> spawnQueue = new Queue<SpawnRequest>();
    public List<EnemyPrefabData> enemyPrefabDatas;
    private Dictionary<EnemyType, GameObject> _prefabLookup;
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
        _prefabLookup = new Dictionary<EnemyType, GameObject>();
        foreach (var data in enemyPrefabDatas)
        {
            if (!_prefabLookup.ContainsKey(data.type))
            {
                _prefabLookup.Add(data.type, data.prefab);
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

        GameObject prefabToSpawn = _prefabLookup[request.enemyType];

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

        GameObject spawnedEnemy = Instantiate(prefabToSpawn, position, rotation);
        _activeEnemies.Add(spawnedEnemy);
    }


    private void RemoveDeathEnemy(GameObject gameObject)
    {
        _activeEnemies.Remove(gameObject);
    }
}
