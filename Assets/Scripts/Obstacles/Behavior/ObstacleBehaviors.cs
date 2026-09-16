using UnityEngine;
using UnityEngine.UIElements;

public enum SpinBehaviorDirection
{
    Clockwise,
    CounterClockwise
}

public abstract class ObstacleBehaviorConfig
{
    public abstract void Process(Transform transform);
}

public class OscillatingConfig : ObstacleBehaviorConfig
{
    public float Speed;
    public float Angle;

    public override void Process(Transform transform)
    {
        float currentAngle = Mathf.Sin(Time.time * Speed) * Angle;
        transform.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
    }
}
public class SpinConfig : ObstacleBehaviorConfig
{
    public Vector3 SpinSpeed;
    public SpinBehaviorDirection Direction = SpinBehaviorDirection.Clockwise;
    public override void Process(Transform transform)
    {
        float directionFactor = Direction == SpinBehaviorDirection.Clockwise ? -1f : 1f;
        Vector3 rotationDelta = SpinSpeed * (directionFactor * Time.deltaTime);
        transform.Rotate(rotationDelta);
    }
}

