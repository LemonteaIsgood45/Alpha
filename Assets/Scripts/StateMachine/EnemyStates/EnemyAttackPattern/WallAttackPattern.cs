using System.Collections.Generic;
using UnityEngine;

public class WallAttackPattern : EnemyAttackPattern
{
    private readonly MonoBehaviour _owner;
    private readonly ObjectPool _projectilePool;
    private List<Vector3> _positions = new();
    private float _angle;
    public WallAttackPattern(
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
    }

    public override void Initialize(EnemyAttackPatternConfig config = null)
    {
        if (config is WallAttackPatternConfig correctTypeConfig)
        {
            _angle = correctTypeConfig.Angle;
        }
        else
        {
            Debug.LogError($"On Enemy Attack State: {_owner.GetType()}: Initialize attack pattern with wrong type of config: WallAttackPattern");
        }

        _positions.Clear();
        _positions = GetPolarHalfTunnelPositions(10f, 1, 50, _angle);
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
    public List<Vector3> GetPolarHalfTunnelPositions(float tunnelRadius, float projectileRadius = 1.0f, float zOffset = 0f, float rollAngleDegrees = 0f)
    {
        List<Vector3> positions = new();

        if (projectileRadius <= 0f || tunnelRadius < projectileRadius)
            return positions;

        float diameter = projectileRadius * 2f;
        float rowSpacing = diameter * Mathf.Sqrt(3f) / 2f;

        float radius = tunnelRadius - projectileRadius;
        float radiusSqr = radius * radius;

        float rotation = rollAngleDegrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rotation);
        float sin = Mathf.Sin(rotation);

        int maxRows = Mathf.FloorToInt(radius / rowSpacing);

        for (int row = -maxRows; row <= maxRows; row++)
        {
            float y = row * rowSpacing;
            float offsetX = (Mathf.Abs(row) % 2) * projectileRadius;

            for (int col = 0; ; col++)
            {
                float x = offsetX + col * diameter;

                if (x > radius)
                    break;

                if (x * x + y * y > radiusSqr)
                    continue;

                float rotatedX = x * cos - y * sin;
                float rotatedY = x * sin + y * cos;

                positions.Add(new Vector3(rotatedX, rotatedY, zOffset));
            }
        }

        return positions;
    }
}