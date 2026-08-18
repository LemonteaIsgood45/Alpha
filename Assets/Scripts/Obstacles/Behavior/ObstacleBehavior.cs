using UnityEngine;

public abstract class ObstacleBehavior : MonoBehaviour
{
    public abstract void OnSpawn();
    public abstract void OnUpdate(float deltaTime);
    public abstract void OnDespawn();
}
