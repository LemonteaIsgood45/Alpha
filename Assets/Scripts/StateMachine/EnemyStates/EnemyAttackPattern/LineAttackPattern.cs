using UnityEngine;
using System.Collections;

public class LineAttackPattern : EnemyAttackPattern
{
    private Vector3 _begin;
    private Vector3 _end;
    private int _numberOfAttack;
    private float _interval;
    private readonly MonoBehaviour _owner;
    private readonly ObjectPool _projectilePool;
    private Coroutine _attackCoroutine;

    public LineAttackPattern(
        MonoBehaviour owner,
        ObjectPool projectilePool) 
    {
        this._owner = owner;
        this._projectilePool = projectilePool;
    }

    public override void Initialize(EnemyAttackPatternConfig config)
    {
        if (config is LineAttackPatternConfig correctTypeConfig)
        {
            _begin = correctTypeConfig.Begin;
            _end = correctTypeConfig.End;
            _numberOfAttack = correctTypeConfig.NumberOfAttack;
            _interval = correctTypeConfig.Interval;
        }
        else
        {
            Debug.LogError($"On Enemy Attack State: {_owner.GetType()}: Initialize attack pattern with wrong type of config: LineAttackPattern");
        }
    }

    public override void ExecutePattern()
    {
        IsFinished = false;
        _attackCoroutine = _owner.StartCoroutine(LineAttackRoutine());
    }

    private IEnumerator LineAttackRoutine()
    {
        if (_numberOfAttack <= 0) yield break;

        for (int i = 0; i < _numberOfAttack; i++)
        {
            float step = (_numberOfAttack > 1) ? (float)i / (_numberOfAttack - 1) : 0f;
            Vector3 target = Vector3.Lerp(_begin, _end, step);

            GameObject projectile = _projectilePool.GetObject();
            Vector3 origin = _owner.transform.position;
            projectile.transform.position = origin;
            projectile.transform.rotation = Quaternion.LookRotation(target - origin);
            projectile.SetActive(true);

            if (_interval != 0)
            {
                yield return new WaitForSeconds(_interval);
            }
        }

        IsFinished = true;
        _attackCoroutine = null;
    }

    public override void StopPattern()
    {
        if (_attackCoroutine == null) return;

        _owner.StopCoroutine(_attackCoroutine);
        _attackCoroutine = null;

        IsFinished = true;
    }
}
