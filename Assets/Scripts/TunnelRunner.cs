using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TunnelRunner : MonoBehaviour
{
    [Header("ObjectPool Ref")]
    [SerializeField] private ObjectPool _tunnelPool;
    [SerializeField] private ObjectPool _configurableObstaclePool;

    [Header("Parameters")]
    [SerializeField] private int _maxWaitingObstacleSpawnStrategy = 5;
    [SerializeField] private float _speed = 50f;
    [SerializeField] private Transform _spawnPoint;
    private List<GameObject> tunnels = new();
    private List<GameObject> activeCoin = new();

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

    private void Start()
    {
        InitSpawnStrategy();
        StartCoroutine(ProcessRulePipeline());
        if (_spawnPoint != null)
        {
            ExecuteObstacleSpawnStrategy(_spawnPoint.position);
        }
        else
        {
            ExecuteObstacleSpawnStrategy(new Vector3(0, 0, 400));
        }
    }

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

    private void InitSpawnStrategy()
    {
        //_obstacleSpawnStrategies.Add(new StandardSpiralSpawnStrategy(
        //    configurableObstaclePool: _configurableObstaclePool,
        //    obstacleName: ObstacleName.Obstacle_Straight_1,
        //    begin: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 0f },
        //    end: new TunnelPoint { angle = 0, radius = 0.5f, zPosition = 100 },
        //    radius: 7,
        //    numberOfObstacle: 5,
        //    loops: 2,
        //    clockwise: true
        //    )); 
    }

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
        float moveDistance = _speed * Time.deltaTime;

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

            strategy.MoveActiveGameObjects(Vector3.back, _speed);

            if (strategy.StrategyEndPoint.transform.position.z <= recycleThreshold)
            {
                strategy.Cleanup();
                _activeObstacleSpawnStrategies.RemoveAt(i);
            }
        }
    }

    void RecycleTunnel(GameObject tunnel)
    {
        float highestZ = LastTunnel.transform.position.z;
        tunnel.transform.position = new Vector3(0, 0, highestZ + tunnelLength);
        LastTunnel = tunnel;
    }
}
