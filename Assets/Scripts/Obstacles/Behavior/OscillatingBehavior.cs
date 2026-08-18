using UnityEngine;

public class OscillatingBehavior : ObstacleBehavior
{
    [SerializeField] private float oscillateSpeed;
    [SerializeField] private float oscillateDistance;
    private Vector3 initialPosition;
    

    public override void OnSpawn()
    {
        enabled = true;
    }
    public override void OnUpdate(float deltaTime)
    {
        float offset = Mathf.Sin(Time.time * oscillateSpeed) * oscillateDistance;
        transform.position = initialPosition + Vector3.right * offset;
    }
    public override void OnDespawn()
    {
        enabled = false;
    }
}
