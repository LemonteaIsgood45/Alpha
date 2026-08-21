using UnityEngine;

public enum SpinBehaviorDirection
{
    Clockwise,
    Anticlockwise
}

public class SpinConfig : ObstacleBehaviorConfig
{
    public Vector3 SpinSpeed;
    public SpinBehaviorDirection Direction = SpinBehaviorDirection.Clockwise;
}

public class SpinBehavior : ObstacleBehavior
{
    private Vector3 spinSpeed = new();
    public override void OnSpawn(ObstacleBehaviorConfig config = null)
    {
        enabled = true;

        if (config is SpinConfig spinConfig)
        {
            this.spinSpeed = spinConfig.Direction == SpinBehaviorDirection.Clockwise
                ? spinConfig.SpinSpeed
                : -spinConfig.SpinSpeed;
        }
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
