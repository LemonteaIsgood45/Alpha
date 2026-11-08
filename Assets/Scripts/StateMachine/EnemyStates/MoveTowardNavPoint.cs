using System.Collections;
using UnityEngine;

public class MoveTowardNavPoint : BaseEnemyState
{
    private Vector3 _currentNavPoint;
    private readonly Rigidbody _rb;
    private readonly float _speed;
    private readonly AnimationCurve _speedCurve;
    private readonly float _stoppingDistance;
    private float _initialDistance;
    private Coroutine _onMove;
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
        if (_onMove == null)
        {
            _onMove = enemy.StartCoroutine(OnMove());
        }
    }
    
    public override void OnExit()
    {
        OnStopMove();
    }

    private IEnumerator OnMove()
    {
        while (Vector3.Distance(_rb.transform.position, _currentNavPoint) >= _stoppingDistance)
        {
            float currentDistance = Vector3.Distance(_rb.transform.position, _currentNavPoint);
            float progress = 1f - Mathf.Clamp01(currentDistance / _initialDistance);
            float currentSpeed = _speed * (_speedCurve != null ? _speedCurve.Evaluate(progress) : 1f);

            Vector3 targetPosition = Vector3.MoveTowards(_rb.transform.position, _currentNavPoint, currentSpeed * Time.fixedDeltaTime);

            _rb.MovePosition(targetPosition);
            yield return new WaitForFixedUpdate();
        }

        _rb.MovePosition(_currentNavPoint);
        yield return null;
    }

    private void OnStopMove()
    {
        if (_onMove == null) return;

        enemy.StopCoroutine(_onMove);
        _onMove = null;
    }
}
