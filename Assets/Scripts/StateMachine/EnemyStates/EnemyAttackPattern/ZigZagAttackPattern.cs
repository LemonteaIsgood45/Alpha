using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZigZagAttackPattern : EnemyAttackPattern
{
    private List<Vector3> _points;
    private int _numberOfAttack;
    private float _interval;
    private readonly MonoBehaviour _owner;
    private readonly ObjectPool _projectilePool;
    private Coroutine _attackCoroutine;

    public ZigZagAttackPattern(
        MonoBehaviour owner, 
        ObjectPool projectilePool)
    {
        _owner = owner;
        _projectilePool = projectilePool;
    }

    public override void Initialize(EnemyAttackPatternConfig config)
    {
        if (config is ZigZagAttackPatternConfig correctTypeConfig)
        {
            _points = correctTypeConfig.Points;
            _numberOfAttack = correctTypeConfig.NumberOfAttack;
            _interval = correctTypeConfig.Interval;
        }
        else
        {
            Debug.LogError($"On Enemy Attack State: {_owner.GetType()}: Initialize attack pattern with wrong type of config: ZigZagAttackPattern");
        }
    }

    public override void ExecutePattern()
    {
        IsFinished = false;
        _attackCoroutine = _owner.StartCoroutine(ZigZagAttackRoutine());
    }

    private IEnumerator ZigZagAttackRoutine()
    {
        List<Vector3> attackPoints = GenerateZigZagPoints();

        if (attackPoints == null || attackPoints.Count == 0)
            yield break;

        for (int i = 0; i < attackPoints.Count; i++)
        {
            Vector3 targetPoint = attackPoints[i];

            GameObject projectile = _projectilePool.GetObject();
            Vector3 origin = _owner.transform.position;
            projectile.transform.position = origin;
            projectile.transform.rotation = Quaternion.LookRotation(targetPoint - origin);
            projectile.SetActive(true);

            if (_interval > 0f)
            {
                yield return new WaitForSeconds(_interval);
            }
        }
        IsFinished = true;
        _attackCoroutine = null;
    }

    public override void StopPattern()
    {
        if (_attackCoroutine != null)
        {
            _owner.StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }

        IsFinished = true;
    }

    private List<Vector3> GenerateZigZagPoints()
    {
        List<Vector3> generatedPoints = new List<Vector3>();

        if (_points == null || _points.Count < 2 || _numberOfAttack <= 0)
            return generatedPoints;

        float totalLength = 0;
        List<float> segmentLengths = new List<float>();

        for (int i = 0; i < _points.Count - 1; i++)
        {
            float length = Vector3.Distance(_points[i], _points[i + 1]);
            totalLength += length;
            segmentLengths.Add(length);
        }

        if (totalLength <= 0f)
            return generatedPoints;

        for (int i = 0; i < _numberOfAttack; i++)
        {
            float t = (_numberOfAttack == 1) ? 0f : (float)i / (_numberOfAttack - 1);
            float targetDist = t * totalLength;

            float currentDist = 0;
            for (int s = 0; s < segmentLengths.Count; s++)
            {
                if (targetDist < currentDist + segmentLengths[s] || s == segmentLengths.Count - 1)
                {
                    float segmentT = (segmentLengths[s] > 0f) ? (targetDist - currentDist) / segmentLengths[s] : 0f;
                    Vector3 point = Vector3.Lerp(_points[s], _points[s + 1], segmentT);
                    generatedPoints.Add(point);
                    break;
                }
                currentDist += segmentLengths[s];
            }
        }

        return generatedPoints;
    }
}