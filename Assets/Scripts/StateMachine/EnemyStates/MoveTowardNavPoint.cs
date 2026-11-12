using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class MoveTowardNavPoint : BaseEnemyState
{
    private readonly Rigidbody _rb;
    private readonly float _speed;
    private readonly AnimationCurve _speedCurve;
    private readonly float _stoppingDistance;
    private readonly Func<Transform> _getTarget;
    private float _initialDistance;
    private Coroutine _onMove;
    public UnityAction OnComplete;
    public MoveTowardNavPoint(
        BaseEnemy enemy,
        Animator animator,
        Rigidbody rb,
        Func<Transform> getTarget,
        AnimationCurve speedCurve,
        float speed,
        float stopingDistance) : base(enemy, animator) 
    {
        _rb = rb;
        _speedCurve = speedCurve;
        _getTarget = getTarget;
        _speed = speed;
        _stoppingDistance = stopingDistance;
    }

    public override void OnEnter()
    {
        _initialDistance = Vector3.Distance(enemy.transform.position, _getTarget().position);
        if (_onMove == null)
        {
            _onMove = enemy.StartCoroutine(OnMove());
        }
    }
    
    public override void OnExit()
    {
        OnStopMove();
        OnComplete?.Invoke();
    }

    private IEnumerator OnMove()
    {
        while (Vector3.Distance(_rb.transform.position, _getTarget().position) >= _stoppingDistance)
        {
            float currentDistance = Vector3.Distance(_rb.transform.position, _getTarget().position);
            float progress = 1f - Mathf.Clamp01(currentDistance / _initialDistance);
            float currentSpeed = _speed * (_speedCurve != null ? _speedCurve.Evaluate(progress) : 1f);

            Vector3 targetPosition = Vector3.MoveTowards(_rb.transform.position, _getTarget().position, currentSpeed * Time.fixedDeltaTime);

            _rb.MovePosition(targetPosition);
            yield return new WaitForFixedUpdate();
        }

        _rb.MovePosition(_getTarget().position);
        OnComplete?.Invoke();
        yield return null;
    }

    private void OnStopMove()
    {
        if (_onMove == null) return;

        enemy.StopCoroutine(_onMove);
        _onMove = null;
    }
}
