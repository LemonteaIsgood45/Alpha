using System.Collections.Generic;
using UnityEngine;

public class ConfigurableObstacle : MonoBehaviour
{
    [SerializeField] public int difficulty = 0;
    private List<GameObject> loadedObstacles;

    private List<ObstacleBehavior> activeBehaviors = new List<ObstacleBehavior>();


    private int multiSpawnCount;

    ObstacleName obstacleName;

    public void Initialize(ObstacleName obstacleName, List<ObstacleBehaviorConfig> obstacleBehaviorConfigs = null)
    {
        activeBehaviors.Clear();
        multiSpawnCount = ObstaclePoolManager.instance.GetMaxMultiCountByName(obstacleName);
        loadedObstacles = ObstaclePoolManager.instance.GetObstaclesByName(obstacleName, 1);

        foreach (GameObject obstacle in loadedObstacles)
        {
            obstacle.transform.position = transform.position;
            obstacle.SetActive(true);
            obstacle.transform.SetParent(transform, worldPositionStays: false);
            obstacle.transform.localPosition = Vector3.zero;

            var behaviors = obstacle.GetComponents<ObstacleBehavior>();
            foreach (var behavior in behaviors)
            {
                ObstacleBehaviorConfig config = behavior switch
                {
                    SpinBehavior => new SpinConfig { SpinSpeed = new Vector3(0, 0, 100), Direction = SpinBehaviorDirection.Clockwise },
                    OscillatingBehavior => new OscillatingConfig { Speed = 5f, Angle = 2f },
                    _ => null
                };

                behavior.OnSpawn(config);
                activeBehaviors.Add(behavior);
            }
        }
        SpawnSingleCoinFromPool();
    }

    public void Initialize(ObstacleName obstacleName, int count, List<ObstacleBehaviorConfig> obstacleBehaviorConfigs = null)
    {
        activeBehaviors.Clear();
    
        multiSpawnCount = ObstaclePoolManager.instance.GetMaxMultiCountByName(obstacleName);

        if (count <= 0)
        {
            Debug.LogError("Why even use this?");
            return;
        }

        if (count > multiSpawnCount)
        {
            Debug.LogError($"Count is larger than the max spawn count: {gameObject.name}, {obstacleName}, {count} count");
            return;
        }

        loadedObstacles = ObstaclePoolManager.instance.GetObstaclesByName(obstacleName, count);

        loadedObstacles[0].TryGetComponent<ObstacleContainer>(out ObstacleContainer script);
        ObstacleMultiSpawnStrategyEnum multiSpawnStrategy = script.data.strategyEnum;

        for (int i = 0; i < loadedObstacles.Count; i++)
        {
            GameObject obstacle = loadedObstacles[i];

            obstacle.SetActive(true);
            obstacle.transform.SetParent(transform, worldPositionStays: false);
            obstacle.transform.localPosition = Vector3.zero;

            float angle = GetStrategyAngle(multiSpawnStrategy, i, count, multiSpawnCount);
            obstacle.transform.localRotation = Quaternion.Euler(0f, 0f, angle);

            var behaviors = obstacle.GetComponents<ObstacleBehavior>();

            foreach (var behavior in behaviors)
            {
                ObstacleBehaviorConfig config = behavior switch
                {
                    SpinBehavior => new SpinConfig { SpinSpeed = new Vector3(0, 0, 100), Direction = SpinBehaviorDirection.Clockwise },
                    OscillatingBehavior => new OscillatingConfig { Speed = 5f, Angle = 2f },
                    _ => null
                };

                behavior.OnSpawn(config);
                activeBehaviors.Add(behavior);
            }
        }
        SpawnSingleCoinFromPool();
    }

    private float GetStrategyAngle(ObstacleMultiSpawnStrategyEnum strategy, int index, int currentCount, int maxCount)
    {
        switch (strategy)
        {
            case ObstacleMultiSpawnStrategyEnum.Equiangular:
                // Spreads obstacles evenly across 360 degrees using maxCount slots
                float step = 360f / maxCount;
                return index * step;

            case ObstacleMultiSpawnStrategyEnum.Perpendicular:
                // Rotates 90 degrees per index
                return index * 90f;

            case ObstacleMultiSpawnStrategyEnum.Across:
                // Alternate opposite sides (0°, 180°, 0°, 180°...)
                return (index % 2) * 180f;

            case ObstacleMultiSpawnStrategyEnum.None:
            default:
                return 0f;
        }
    }

    public void SpawnSingleCoinFromPool()
    {
        List<Transform> allAvailableSockets = new List<Transform>();

        foreach (Transform child in GetComponentsInChildren<Transform>())
        {
            if (child.CompareTag("Socket"))
            {
                allAvailableSockets.Add(child);
            }
        }

        if (allAvailableSockets.Count == 0)
        {
            Debug.LogWarning($"[ConfigurableObstacle] No child tagged 'Socket' was found on {gameObject.name}");
            return;
        }

        int randomIndex = Random.Range(0, allAvailableSockets.Count);
        Transform chosenSocket = allAvailableSockets[randomIndex];

        GameObject coin = CoinPoolManager.instance.GetCoin();

        if(coin == null)
        {
            Debug.LogError("[ConfigurableObstacle] CoinPoolManager returned null coin!");
            return;
        }
        ;

        coin.transform.SetParent(chosenSocket);
        coin.transform.localScale = chosenSocket.localScale;
        coin.transform.rotation = chosenSocket.rotation;
        coin.transform.position = chosenSocket.position;

        coin.SetActive(true);
    }

    private void Update()
    {
        foreach(ObstacleBehavior behavior in activeBehaviors)
        {
            behavior.OnUpdate(Time.deltaTime);
        }
    }

    public void Destroy()
    {
        foreach (ObstacleBehavior behavior in activeBehaviors)
        {
            behavior.OnDespawn();
        }

        foreach (GameObject obstacle in loadedObstacles)
        {
            obstacle.transform.SetParent(null);
            ObstaclePoolManager.instance.ReturnObstacle(obstacleName, obstacle);
            obstacle.SetActive(false);
        }
        loadedObstacles.Clear();
    }
}
