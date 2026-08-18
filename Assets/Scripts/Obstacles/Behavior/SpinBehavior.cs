using UnityEngine;

public class SpinBehavior : ObstacleBehavior
{
    [SerializeField] private Vector3 spinSpeed = new Vector3(0, 0, 90);
    public override void OnSpawn()
    {
        enabled = true;
    }

    public override void OnUpdate(float deltaTime)
    {
        transform.Rotate(spinSpeed * deltaTime);
    }

    public override void OnDespawn()
    {
        enabled = false;
    }
}
