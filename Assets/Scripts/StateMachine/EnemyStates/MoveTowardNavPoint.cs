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
    private const float MinSpeedFactor = 0.1f;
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
        OnStopMove();
        _initialDistance = Mathf.Max(Vector3.Distance(enemy.transform.position, _getTarget().position), 0.01f);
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
        while (true)
        {
            Vector3 target = _getTarget().position;
            float dist = Vector3.Distance(_rb.position, target);
            if (dist < _stoppingDistance) break;

            float progress = 1f - Mathf.Clamp01(dist / _initialDistance);
            float factor = _speedCurve != null
                ? Mathf.Max(_speedCurve.Evaluate(progress), MinSpeedFactor)
                : 1f;

            _rb.MovePosition(Vector3.MoveTowards(_rb.position, target, _speed * factor * Time.fixedDeltaTime));
            yield return new WaitForFixedUpdate();
        }

        _rb.MovePosition(_getTarget().position);
        _onMove = null;
        OnComplete?.Invoke();
    }

    private void OnStopMove()
    {
        if (_onMove == null) return;

        enemy.StopCoroutine(_onMove);
        _onMove = null;
    }
}
