using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Scriptable Objects/ObstacleData")]
public class ObstacleData : ScriptableObject
{
    public ObstacleName obstacleName;
    public int maxMultiSpawnCount = 1;
    public int difficulty = 0;
    public ObstacleMultiSpawnStrategyEnum strategyEnum;
}
