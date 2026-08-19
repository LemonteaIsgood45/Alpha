using System.Collections;
using UnityEditor;
using UnityEngine;

public class ObstacleLinearSpawn : ISpawnStrategy
{
    public float durationInSeconds { get; }
    private float interval;
    private Vector3 spinSpeed;
    private ObstacleName obstacleName;

    public ObstacleLinearSpawn(float durationInSeconds, float interval, ObstacleName obstacleName, Vector3 spinSpeed)
    {
        this.obstacleName = obstacleName;
        this.spinSpeed = spinSpeed;
        this.interval = interval;
        this.durationInSeconds = durationInSeconds;
    }
    public void ExecuteStrategy(TunnelRunner tunnelRunner, Vector3 spawnOrigin, Vector3 rotationOrigin)
    {
        tunnelRunner.StartCoroutine(SpawnStrategy(tunnelRunner, spawnOrigin, rotationOrigin));
    }

    IEnumerator SpawnStrategy(TunnelRunner tunnelRunner, Vector3 spawnOrigin, Vector3 rotationOrigin)
    {
        float timer = 0f;
        while (timer < durationInSeconds)
        {
            tunnelRunner.ObstacleNameSpawn(obstacleName, spawnOrigin, rotationOrigin);
            yield return new WaitForSeconds(interval);
            timer += interval;
        }
    }
}
