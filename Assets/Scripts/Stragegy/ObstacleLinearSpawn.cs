using System.Collections;
using UnityEditor;
using UnityEngine;

public class ObstacleLinearSpawn : ISpawnStrategy
{
    public float durationInSeconds { get; }
    private float interval;
    private Vector3 spinSpeed;
    private ObstacleName obstacleName;
    private float rotationOffset;

    public ObstacleLinearSpawn(float durationInSeconds, float interval, ObstacleName obstacleName, Vector3 spinSpeed, float rotationOffset)
    {
        this.obstacleName = obstacleName;
        this.spinSpeed = spinSpeed;
        this.interval = interval;
        this.durationInSeconds = durationInSeconds;
        this.rotationOffset = rotationOffset;
    }
    public void ExecuteStrategy(TunnelRunner tunnelRunner, Vector3 spawnOrigin, Vector3 rotationOrigin)
    {
        tunnelRunner.StartCoroutine(SpawnStrategy(tunnelRunner, spawnOrigin, rotationOrigin));
    }

    IEnumerator SpawnStrategy(TunnelRunner tunnelRunner, Vector3 spawnOrigin, Vector3 rotationOrigin)
    {
        float timer = 0f;
        int i = 0;
        while (timer < durationInSeconds)
        {
            tunnelRunner.ObstacleNameSpawn(obstacleName, spawnOrigin, rotationOrigin + new Vector3(0, 0, i * rotationOffset));
            yield return new WaitForSeconds(interval);
            timer += interval;
            i++;
        }
    }
}
