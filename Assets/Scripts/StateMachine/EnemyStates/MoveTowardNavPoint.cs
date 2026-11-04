using UnityEngine;

public class MoveTowardNavPoint : BaseEnemyState
{
    private Vector3 _currentNavPoint;
    private readonly Rigidbody _rb;
    private readonly float _speed;
    private readonly AnimationCurve _speedCurve;
    private readonly float _stoppingDistance;
    private float _initialDistance;
    public MoveTowardNavPoint(
        BaseEnemy enemy,
        Animator animator,
        Rigidbody rb,
        Vector3 currentNavPoint,
        AnimationCurve speedCurve,
        float speed,
        float stopingDistance) : base(enemy, animator) 
    {
        this._rb = rb;
        this._currentNavPoint = currentNavPoint;
        this._speedCurve = speedCurve;
        this._speed = speed;
        this._stoppingDistance = stopingDistance;
    }

    public override void OnEnter()
    {
        _initialDistance = Vector3.Distance(enemy.transform.position, _currentNavPoint);
    }
    
    public override void FixedUpdate()
    {
        OnMove();
    }

    public override void OnExit()
    {
        OnStopMove();
    }

    private void OnMove()
    {
        float currentDistance = Vector3.Distance(enemy.transform.position, _currentNavPoint);

        if (currentDistance > _stoppingDistance)
        {
            Vector3 direction = (_currentNavPoint - enemy.transform.position).normalized;

            float progress = 1f - Mathf.Clamp01(currentDistance / _initialDistance);
            float currentSpeed = _speed * (_speedCurve != null ? _speedCurve.Evaluate(progress) : 1f);

            _rb.linearVelocity = direction * currentSpeed;
        }
        else
        {
            _rb.linearVelocity = Vector3.zero;
        }
    }

    private void OnStopMove()
    {
        _rb.linearVelocity = Vector3.zero;
    }
}
