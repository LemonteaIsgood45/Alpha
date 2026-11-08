using UnityEngine;

public struct ProjectileData
{
    public Vector3 TargetPosition;
    public Vector3 WaitingPosition;
}

public abstract class Projectile : MonoBehaviour
{
    public abstract void Initialize(ProjectileData data);
    public abstract void OnStart();
}
