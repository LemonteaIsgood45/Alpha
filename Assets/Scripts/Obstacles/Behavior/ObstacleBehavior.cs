using UnityEngine;


public abstract class ObstacleBehaviorConfig { }
public abstract class ObstacleBehavior : MonoBehaviour
{
    public abstract void OnSpawn(ObstacleBehaviorConfig config = null);
    public abstract void OnUpdate(float deltaTime);
    public abstract void OnDespawn();
}
