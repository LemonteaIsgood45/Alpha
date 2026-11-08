using UnityEngine;

public class EnemyHoveringState : BaseEnemyState
{
    public EnemyHoveringState(
        BaseEnemy enemy, 
        Animator animator,
        Rigidbody rb) : base(enemy, animator) 
    {
        this._rb = rb;
    }

    public readonly float VerticalAmplitude = 0.5f; 
    public readonly float VerticalFrequency = 1.5f;

    public readonly float HorizontalRadius = 0.3f;
    public readonly float HorizontalFrequency = 1.0f;

    [Header("Rotational Tilt")]
    public float TiltAngle = 5.0f;         

    private Vector3 _hoverPoint;
    private float _startTime;
    private readonly Rigidbody _rb;

    public override void OnEnter()
    {
        _hoverPoint = enemy.transform.position;
        _startTime = Time.time;
    }
    
    public override void FixedUpdate()
    {
        float elapsedTime = Time.time - _startTime;

        float offsetY = Mathf.Sin(elapsedTime * VerticalFrequency) * VerticalAmplitude;
        float offsetX = Mathf.Cos(elapsedTime * HorizontalFrequency) * HorizontalRadius;
        float offsetZ = Mathf.Sin(elapsedTime * HorizontalFrequency) * HorizontalRadius;

        Vector3 targetPosition = _hoverPoint + new Vector3(offsetX, offsetY, offsetZ);

        _rb.MovePosition(targetPosition);

        float tiltX = Mathf.Sin(elapsedTime * HorizontalFrequency) * TiltAngle;
        float tiltZ = Mathf.Cos(elapsedTime * HorizontalFrequency) * TiltAngle;

        Quaternion targetRotation = Quaternion.Euler(tiltX, 0f, tiltZ);
        _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, targetRotation, Time.fixedDeltaTime * 5f));
    }
}
