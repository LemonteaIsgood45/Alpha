using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MoveBetweenNavPoints : BaseEnemyState
{
    private readonly Transform _currentNavPoint;
    private readonly Rigidbody _rb;
    private readonly float _speed;
    private readonly AnimationCurve _speedCurve;
    private readonly LayerMask _layerMask;
    private readonly float SegmentDuration = 1.0f;

    private readonly Collider[] _onMoveHitBuffer = new Collider[2];
    private readonly float CheckDistance = 4f;
    private readonly float ArrivalThreshold = 0.005f;
    private readonly float ChangeMoveDirectionAngle = 70f;
    private Coroutine _onMoveCoroutine;
    public UnityAction OnSwitchingNavPointEnded;

    public MoveBetweenNavPoints(
        BaseEnemy enemy,
        Animator animator,
        LayerMask layerMask,
        Rigidbody rb,
        Transform currentNavPoint,
        AnimationCurve speedCurve,
        float speed) : base(enemy, animator)
    {
        this._layerMask = layerMask;
        this._rb = rb;
        this._currentNavPoint = currentNavPoint;
        this._speedCurve = speedCurve;
        this._speed = speed;
    }

    public override void OnEnter()
    {
        if (_onMoveCoroutine == null)
        {
            _onMoveCoroutine = enemy.StartCoroutine(OnMoveZigZag());
        }
    }

    public override void OnExit()
    {
        OnStopMove();
        OnSwitchingNavPointEnded.Invoke();
    }

    private void OnStopMove()
    {
        if (_onMoveCoroutine != null)
        {
            enemy.StopCoroutine(_onMoveCoroutine);
            _onMoveCoroutine = null;
        }
    }

    private IEnumerator OnMoveZigZag()
    {
        while (Vector3.Distance(enemy.transform.position, _currentNavPoint.position) >= ArrivalThreshold)
        {
            Vector3 segmentStart = enemy.transform.position;
            Vector3 segmentEnd;

            if (Vector3.Distance(segmentStart, _currentNavPoint.position) <= CheckDistance)
            {
                segmentEnd = _currentNavPoint.position;
            }
            else
            {
                Vector3 moveDir = GetMoveDirection();
                segmentEnd = segmentStart + (moveDir * CheckDistance);
            }

            float elapsedTime = 0f;

            while (elapsedTime < SegmentDuration)
            {
                elapsedTime += Time.fixedDeltaTime;
                float t = Mathf.Clamp01(elapsedTime / SegmentDuration);

                float currentEasedT = _speedCurve.Evaluate(t);

                Vector3 targetPos = Vector3.Lerp(segmentStart, segmentEnd, currentEasedT);

                _rb.MovePosition(targetPos);

                yield return new WaitForFixedUpdate();
            }
        }

        _rb.MovePosition(_currentNavPoint.position);

        OnSwitchingNavPointEnded?.Invoke();
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 directionToTarget = (_currentNavPoint.position - enemy.transform.position).normalized;
        Vector3 center = enemy.transform.position + (directionToTarget * CheckDistance / 2);
        Vector3 halfExtend = new Vector3(2, 2, CheckDistance / 2);

        int hits = Physics.OverlapBoxNonAlloc(center, halfExtend, _onMoveHitBuffer, enemy.transform.rotation, _layerMask);

        if (hits == 0)
        {
            return directionToTarget;
        }

        List<Vector3> candidateAngles = new List<Vector3>
        {
            new Vector3(0, -ChangeMoveDirectionAngle, 0),
            new Vector3(0, ChangeMoveDirectionAngle, 0),
            new Vector3(-ChangeMoveDirectionAngle, 0, 0),
            new Vector3(ChangeMoveDirectionAngle, 0, 0),
        };

        Quaternion originalRot = Quaternion.LookRotation(directionToTarget);

        List<Vector3> clearDirections = new List<Vector3>();

        foreach (var angle in candidateAngles)
        {
            Quaternion rotation = originalRot * Quaternion.Euler(angle);

            Vector3 rotCenter = enemy.transform.position + (rotation * Vector3.forward * (CheckDistance / 2));

            int hit = Physics.OverlapBoxNonAlloc(rotCenter, halfExtend, _onMoveHitBuffer, rotation, _layerMask);

            if (hit <= 0)
            {
                clearDirections.Add(rotation * Vector3.forward);
            }
        }

        if (clearDirections.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, clearDirections.Count);
            return clearDirections[index];
        }
        return directionToTarget;
    }
}