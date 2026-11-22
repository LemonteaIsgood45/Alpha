using System;
using System.Collections.Generic;
using UnityEngine;

public enum BehaviorKind { Spin, Oscillating }

[Serializable]
public class BehaviorEntry
{
    public BehaviorKind kind;

    [Header("Spin")]
    public Vector3 spinSpeed = new Vector3(0, 0, 90f);
    public SpinBehaviorDirection direction;

    [Header("Oscillating")]
    public float speed = 2f;
    public float angle = 45f;

    public ObstacleBehaviorConfig ToConfig()
    {
        switch (kind)
        {
            case BehaviorKind.Spin:
                return new SpinConfig { SpinSpeed = spinSpeed, Direction = direction };
            default:
                return new OscillatingConfig { Speed = speed, Angle = angle };
        }
    }
}

[CreateAssetMenu(menuName = "Tunnel/Spawn/Behavior Set", fileName = "BehaviorSet")]
public class ObstacleBehaviorSetSO : ScriptableObject
{
    public List<BehaviorEntry> behaviors = new();

    public ObstacleBehaviorConfig[] Build()
    {
        var result = new ObstacleBehaviorConfig[behaviors.Count];
        for (int i = 0; i < behaviors.Count; i++)
            result[i] = behaviors[i].ToConfig();
        return result;
    }
}