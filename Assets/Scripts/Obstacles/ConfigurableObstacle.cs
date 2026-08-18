using System.Collections.Generic;
using UnityEngine;

public class ConfigurableObstacle : MonoBehaviour
{
    [SerializeField] public int difficulty = 0;
    private List<GameObject> loadedObstacles;

    private List<ObstacleBehavior> activeBehaviors = new List<ObstacleBehavior>();

    private int multiSpawnCount;

    ObstacleName obstacleName;

    public void Initialize(int difficulty)
    {
        var result =  ObstaclePoolManager.instance.GetObstacleNameByDifficulty(difficulty);
        obstacleName = result.obstacleName;
        activeBehaviors.Clear();
        //make something to dictate how to multispawn.
        multiSpawnCount = result.maxMultiSpawnCount;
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
                behavior.OnSpawn();
                activeBehaviors.Add(behavior);
            }
        }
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
    }

}
