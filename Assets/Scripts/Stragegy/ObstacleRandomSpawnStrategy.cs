using System.Collections;
using UnityEngine;

public class ObstacleRandomSpawnStrategy : ISpawnStrategy
{
    public float durationInSeconds { get; }
    private float interval;

    public ObstacleRandomSpawnStrategy(float durationInSeconds, float interval)
    {
        this.durationInSeconds = durationInSeconds;
        this.interval = interval;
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
            tunnelRunner.ObstacleRandomSpawn(spawnOrigin, rotationOrigin);
            yield return new WaitForSeconds(interval);
            timer += interval;
        }
    }
}
