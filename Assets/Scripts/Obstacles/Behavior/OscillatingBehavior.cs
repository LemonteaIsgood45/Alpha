using UnityEngine;


public class OscillatingConfig : ObstacleBehaviorConfig
{
    public float Speed;
    public float Angle;
}
public class OscillatingBehavior : ObstacleBehavior
{
    [SerializeField] private float oscillateSpeed;
    [SerializeField] private float oscillateAngle;
    private Vector3 initialPosition;
    

    public override void OnSpawn(ObstacleBehaviorConfig config = null)
    {
        enabled = true;

        if (config is OscillatingConfig oscillatingConfig)
        {
            this.oscillateAngle = oscillatingConfig.Angle;
            this.oscillateSpeed = oscillatingConfig.Speed;
        }
    }
    public override void OnUpdate(float deltaTime)
    {
        float offset = Mathf.Sin(Time.time * oscillateSpeed) * oscillateAngle;
        transform.position = initialPosition + Vector3.right * offset;
    }
    public override void OnDespawn()
    {
        enabled = false;
    }
}
