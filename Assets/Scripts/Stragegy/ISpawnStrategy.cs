using UnityEngine;

public interface ISpawnStrategy
{
    float durationInSeconds { get; }
    void ExecuteStrategy(TunnelRunner tunnelRunner, Vector3 spawnOrigin, Vector3 rotationOrigin);
}
