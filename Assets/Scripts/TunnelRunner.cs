using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TunnelRunner : MonoBehaviour
{
    private List<GameObject> tunnels = new();
    private List<GameObject> activeObstacles = new();

    private List<GameObject> activeCoin = new();
    public ObjectPool configurableObstacles;

    public List<ObstacleName> activeObstacleNames;

    float speed;

    //z - axis
    float recycleThreshold = -100f;
    float tunnelLength = 99;

    List<ISpawnStrategy> iSpawnStrategy = new();
    GameObject LastTunnel;
    float maxSpawn;

    private void Awake()
    {
        maxSpawn = (GameManager.instance.totalTunnelSectionLoaded - 1) * tunnelLength;
        for (int i = 0; i < GameManager.instance.totalTunnelSectionLoaded; i++)
        {
            GameObject tunnel = GameManager.instance.tunnelPool.GetObject();
            tunnel.transform.position = transform.position + new Vector3(0, 0, tunnelLength) * i;
            tunnel.transform.localScale = transform.localScale;
            tunnel.SetActive(true);
            tunnels.Add(tunnel);
        }

        activeObstacleNames = ObstaclePoolManager.instance.GetRegisteredObstacleName();
        LastTunnel = tunnels[tunnels.Count - 1];
        speed = GameManager.instance.tunnelSpeed;
    }

    private void Start()
    {
        InitSpawnStrategy();
        StartCoroutine(ProcessRulePipeline());
    }

    private IEnumerator ProcessRulePipeline()
    {
        while (true)
        {
            ISpawnStrategy strategy = iSpawnStrategy[UnityEngine.Random.Range(0, iSpawnStrategy.Count)];
            Vector3 rotated = new Vector3(0, 0, UnityEngine.Random.Range(0, 360));
            strategy.ExecuteStrategy(this, new Vector3(0, 0, maxSpawn), rotated);
            yield return new WaitForSeconds(strategy.durationInSeconds);
        }
    }

    private void InitSpawnStrategy()
    {
        iSpawnStrategy.Add(new ObstacleRandomSpawnStrategy(1000, 1));

        //iSpawnStrategy.Add(new ObstacleLinearSpawn(100, 1, ObstacleName.Curve, new Vector3(0, 0, 90), 30));
        //iSpawnStrategy.Add(new ObstacleLinearSpawn(100, 1, ObstacleName.Rectangle, new Vector3(0, 0, 90)));
        //iSpawnStrategy.Add(new ObstacleLinearSpawn(100, 1, ObstacleName.Square, new Vector3(0, 0, 90)));
        //iSpawnStrategy.Add(new ObstacleLinearSpawn(100, 1, ObstacleName.triangle, new Vector3(0, 0, 90)));
    }

    private void Update()
    {
        float moveDistance = speed * Time.deltaTime;

        for (int i = 0; i < tunnels.Count; i++)
        {
            tunnels[i].transform.Translate(Vector3.back * moveDistance, Space.World);

            if (tunnels[i].transform.position.z <= recycleThreshold)
            {
                RecycleTunnel(tunnels[i]);
            }
        }

        for (int i = activeObstacles.Count - 1; i >= 0; i--)
        {
            activeObstacles[i].transform.Translate(Vector3.back * moveDistance, Space.World);
            if (activeObstacles[i].transform.position.z <= recycleThreshold)
            {
                RecycleObstacle(activeObstacles[i], i);
            }
        }
    }

    public void RegisterCoin(GameObject gameObject)
    {
        activeCoin.Add(gameObject);
    }

    public void ObstacleRandomSpawn(Vector3 spawnOrigin, Vector3 rotationOrigin)
    {
        ObstacleName obstacleName = ObstaclePoolManager.instance.OnRandomGetObstacleName();
        GameObject obstacle = configurableObstacles.GetObject();
        obstacle.transform.position = spawnOrigin;
        obstacle.transform.rotation = Quaternion.Euler(rotationOrigin);
        obstacle.TryGetComponent<ConfigurableObstacle>(out ConfigurableObstacle script);
        var config = new SpinConfig
        {
            SpinSpeed = new Vector3(0, 0, 50f),
            Direction = SpinBehaviorDirection.Clockwise
        };
        script.Initialize(obstacleName, 1, config);
        obstacle.SetActive(true);
        activeObstacles.Add(obstacle);
    }

    public void ObstacleNameSpawn(ObstacleName obstacleName, Vector3 spawnOrigin, Vector3 rotationOrigin)
    {
        GameObject obstacle = configurableObstacles.GetObject();

        obstacle.transform.position = spawnOrigin;
        obstacle.transform.rotation = Quaternion.Euler(rotationOrigin);
        obstacle.TryGetComponent<ConfigurableObstacle>(out ConfigurableObstacle script);
        var config = new SpinConfig
        {
            SpinSpeed = new Vector3(0, 0, 50f),
            Direction = SpinBehaviorDirection.Clockwise
        };
        script.Initialize(obstacleName, 1, config);

        obstacle.SetActive(true);
        activeObstacles.Add(obstacle);
    }

    void RecycleTunnel(GameObject tunnel)
    {
        float highestZ = LastTunnel.transform.position.z;
        tunnel.transform.position = new Vector3(0, 0, highestZ + tunnelLength);
        LastTunnel = tunnel;
    }

    private void RecycleObstacle(GameObject obstacle, int index)
    {
        obstacle.TryGetComponent<ConfigurableObstacle>(out var script);
        script.ReturnObstacles();
        obstacle.SetActive(false);
        activeObstacles.RemoveAt(index);
    }
}
