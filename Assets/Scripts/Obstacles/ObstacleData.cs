using UnityEngine;

public enum ObstacleName
{
    NoName,
    Square,
    Rectangle,
    Curve,
    triangle
}

//Maybe Change to scriptable object

public class ObstacleData : MonoBehaviour
{
    [SerializeField] public ObstacleName obstacleName;
    [SerializeField] public int maxMultiSpawnCount = 1;
    [SerializeField] public int difficulty = 0;
}
