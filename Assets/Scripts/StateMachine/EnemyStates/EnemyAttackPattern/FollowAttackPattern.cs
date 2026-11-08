using UnityEngine;
using System.Collections;

public class FollowAttackPattern : EnemyAttackPattern
{
    private readonly MonoBehaviour _owner;
    private readonly ObjectPool _projectilePool;
    private int _numberOfAttack;
    private float _interval;
    private Transform _targetTransform;
    private Coroutine _attackCoroutine;
    public FollowAttackPattern(
        MonoBehaviour owner,
        ObjectPool projectilePool)
    {
        _owner = owner;
        _projectilePool = projectilePool;
    }
    public override void ExecutePattern()
    {
        IsFinished = false;
        _attackCoroutine = _owner.StartCoroutine(FollowAttackRoutine());
    }

    public override void Initialize(EnemyAttackPatternConfig config = null)
    {
        if (config is FollowAttackPatternConfig correctTypeConfig)
        {
            _numberOfAttack = correctTypeConfig.NumberOfAttack;
            _interval = correctTypeConfig.Interval;
            _targetTransform = correctTypeConfig.TargetTransform;
        }
        else
        {
            Debug.LogError($"On Enemy Attack State: {_owner.GetType()}: Initialize attack pattern with wrong type of config: FollowAttackPattern");
        }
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

    private IEnumerator FollowAttackRoutine()
    {
        while (_numberOfAttack > 0)
        {
            var projectile = _projectilePool.GetObject();
            var origin = _owner.transform.position;

            projectile.transform.position = origin;
            projectile.transform.rotation = Quaternion.LookRotation(_targetTransform.position - origin);

            projectile.SetActive(true);
            _numberOfAttack--;

            yield return new WaitForSeconds(_interval);
        }

        IsFinished = true;
    }
}