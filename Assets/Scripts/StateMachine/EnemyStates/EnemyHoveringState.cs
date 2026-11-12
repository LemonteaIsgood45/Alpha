using System;
using UnityEngine;

public class EnemyHoveringState : BaseEnemyState
{
    public readonly float VerticalAmplitude = 0.5f;
    public readonly float VerticalFrequency = 1.5f;
    public readonly float HorizontalRadius = 0.3f;
    public readonly float HorizontalFrequency = 1.0f;

    public float TiltAngle = 5.0f;
    private const float BlendTime = 0.5f;
    private const float FollowTime = 0.3f;

    private Vector3 _center;
    private Vector3 _centerVelocity;
    private float _startTime;
    private readonly Rigidbody _rb;
    private readonly Func<Transform> _getTarget;

    public EnemyHoveringState(
        BaseEnemy enemy, 
        Animator animator, 
        Rigidbody rb,
        Func<Transform> getTarget) : base(enemy, animator)
    {
        _rb = rb;
        _getTarget = getTarget;
    }

    public override void OnEnter()
    {
        _center = _rb.position;
        _centerVelocity = Vector3.zero;
        _startTime = Time.time;
    }

    public override void FixedUpdate()
    {
        float elapsed = Time.time - _startTime;

        _center = Vector3.SmoothDamp(
            _center, _getTarget().position, ref _centerVelocity,
            FollowTime, Mathf.Infinity, Time.fixedDeltaTime);

        Vector3 offset = new Vector3(
            Mathf.Cos(elapsed * HorizontalFrequency) * HorizontalRadius,
            Mathf.Sin(elapsed * VerticalFrequency) * VerticalAmplitude,
            Mathf.Sin(elapsed * HorizontalFrequency) * HorizontalRadius);
        float w = Mathf.SmoothStep(0f, 1f, elapsed / BlendTime);

        _rb.MovePosition(_center + offset * w);

        float tiltX = Mathf.Sin(elapsed * HorizontalFrequency) * TiltAngle * w;
        float tiltZ = Mathf.Cos(elapsed * HorizontalFrequency) * TiltAngle * w;

        Quaternion targetRotation = Quaternion.Euler(tiltX, 0f, tiltZ);
        _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, targetRotation, Time.fixedDeltaTime * 5f));
    }
}