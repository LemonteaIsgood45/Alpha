using System.Collections.Generic;
using UnityEngine;

public class XOAttackPattern : EnemyAttackPattern
{
    private float _radius = 10;
    private float _spacing = 2;
    private float _projectileRadius = 1;
    private Vector3 _center;
    private int _row;
    private int _col;
    private List<Vector3> _positions = new();
    private readonly MonoBehaviour _owner;
    private readonly ObjectPool _projectilePool;

    public XOAttackPattern(
        MonoBehaviour owner,
        ObjectPool projectilePool)
    {
        _owner = owner;
        _projectilePool = projectilePool;
    }

    public override void ExecutePattern()
    {
        IsFinished = false;
        SpawnProjectile();
        _positions.Clear();
    }

    public override void Initialize(EnemyAttackPatternConfig config)
    {
        if (config is XOAttackPatternConfig correctTypeConfig)
        {
            _center = correctTypeConfig.Center;
            _row = correctTypeConfig.Row;
            _col = correctTypeConfig.Column;
        }
        else
        {
            Debug.LogError($"On Enemy Attack State: {_owner.GetType()}: Initialize attack pattern with wrong type of config: XOAttackPattern");
        }
        _positions.Clear();
        GeneratePositions();
    }

    public override void StopPattern()
    {

        IsFinished = true;
    }

    private void SpawnProjectile()
    {
        foreach (var position in _positions)
        {
            var gameObject = _projectilePool.GetObject();
            gameObject.transform.position = _owner.gameObject.transform.position;
            gameObject.transform.rotation = Quaternion.LookRotation(Vector3.back);
            gameObject.SetActive(true);
            if (gameObject.TryGetComponent<Projectile>(out Projectile script))
            {
                script.Initialize(new ProjectileData
                {
                    WaitingPosition = position
                });
                script.OnStart();
            }
        }
        IsFinished = true;
    }

    private void GeneratePositions()
    {
        for (int i = 0; i < _row; i++)
        {
            float stepRow = _spacing + _projectileRadius;
            float distRow = ((-_row / 2) + i) * stepRow;

            for (int j = 0; j < _col; j++)
            {
                float stepCol = _spacing + _projectileRadius;
                float distCol = ((-_col / 2) + j) * stepCol;
                Vector3 position = new Vector3(distRow, distCol, _center.z);

                if (Vector3.Distance(position, _center) <= _radius)
                {
                    _positions.Add(position);
                }
            }
        }

        for (int i = 1; i < _row; i++)
        {
            float stepRow = _spacing + _projectileRadius;
            float distRow = (((float)-_row / 2) + i) * stepRow;

            for (int j = 1; j < _col; j++)
            {
                float stepCol = _spacing + _projectileRadius;
                float distCol = (((float)-_col / 2) + j) * stepCol;
                Vector3 position = new Vector3(distRow, distCol, _center.z);

                if (Vector3.Distance(position, _center) <= _radius)
                {
                    _positions.Add(position);
                }
            }
        }
    }
}