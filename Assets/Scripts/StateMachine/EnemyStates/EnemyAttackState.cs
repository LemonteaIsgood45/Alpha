using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyAttackState : BaseEnemyState
{
    private EnemyAttackPattern _currentAttackPattern;
    private readonly ObjectPool _basicProjectilePool;
    private readonly ObjectPool _waitingProjectilePool;
    private readonly Transform _playerTransform;
    private float _radius = 10f;
    public UnityAction OnAttackEnded;
    private readonly List<EnemyAttackPattern> _availablePatterns = new List<EnemyAttackPattern>();

    public EnemyAttackState(
        BaseEnemy enemy,
        Animator animator,
        Transform playerTransform,
        ObjectPool basicProjectilePool,
        ObjectPool waitingProjectilePool,
        EnemyAttackPattern pattern = null) : base(enemy, animator)
    {
        this._playerTransform = playerTransform;
        this._basicProjectilePool = basicProjectilePool;
        this._waitingProjectilePool = waitingProjectilePool;
        this._currentAttackPattern = pattern;

        InitAttackPattern();
    }

    public override void OnEnter()
    {
        SetRandomAttackPattern();
        _currentAttackPattern.ExecutePattern();
    }

    public override void Update()
    {
        if (_currentAttackPattern == null || _currentAttackPattern.IsFinished)
        {
            OnAttackEnded?.Invoke();
        }
    }

    public override void OnExit()
    {
        _currentAttackPattern?.StopPattern();
        OnAttackEnded?.Invoke();
    }

    public void SetAttackPattern(EnemyAttackPattern pattern)
    {
        _currentAttackPattern?.StopPattern();

        _currentAttackPattern = pattern;
    }

    private LineAttackPatternConfig RandomLineAttackConfig()
    {
        float innerRadius = _radius * 0.8f;
        float outerRadius = _radius;
        float randomDistance = Random.Range(innerRadius, outerRadius);

        float randomAngle = Random.Range(0f, Mathf.PI * 2f);

        Vector2 randomBegin = new Vector2(
            Mathf.Cos(randomAngle) * randomDistance,
            Mathf.Sin(randomAngle) * randomDistance
        );

        float oppositeAngle = randomAngle + Mathf.PI;
        Vector2 randomEnd = new Vector2(
            Mathf.Cos(oppositeAngle) * randomDistance,
            Mathf.Sin(oppositeAngle) * randomDistance
        );

        int number = Random.Range(10, 12);

        return new LineAttackPatternConfig
        {
            Begin = new Vector3(randomBegin.x, randomBegin.y, 0f),
            End = new Vector3(randomEnd.x, randomEnd.y, 0f),
            NumberOfAttack = number,
            Interval = 0
        };
    }

    private ZigZagAttackPatternConfig RandomZigZagAttackConfig()
    {
        int numberOfPoints = Random.Range(2, 5);
        int numberOfAttack = Random.Range(20, 30);
        List<Vector3> points = new();

        float innerRadius = _radius * 0.8f;
        float outerRadius = _radius;

        float currentAngle = Random.Range(0f, Mathf.PI * 2f);
        float currentDistance = Random.Range(innerRadius, outerRadius);

        for (int i = 0; i < numberOfPoints; i++)
        {
            if (i > 0)
            {
                float angleOffset = Random.Range(Mathf.Deg2Rad * 140f, Mathf.Deg2Rad * 220f);
                currentAngle += angleOffset;

                currentDistance = Random.Range(innerRadius, outerRadius);
            }

            float x = Mathf.Cos(currentAngle) * currentDistance;
            float y = Mathf.Sin(currentAngle) * currentDistance;

            points.Add(new Vector3(x, y, 0f));
        }

        return new ZigZagAttackPatternConfig
        {
            Points = points,
            NumberOfAttack = numberOfAttack,
            Interval = 0
        };
    }

    private XOAttackPatternConfig RandomXOAttackConfig()
    {
        return new XOAttackPatternConfig
        {
            Center = new Vector3(0, 0, 70),
            Row = 9,
            Column = 9
        };
    }

    private void InitAttackPattern()
    {
        var line_1 = new LineAttackPattern(enemy, _basicProjectilePool);
        _availablePatterns.Add(line_1);
        var zigzag_1 = new ZigZagAttackPattern(enemy, _basicProjectilePool);
        _availablePatterns.Add(zigzag_1);
        var XO_1 = new XOAttackPattern(enemy, _waitingProjectilePool);
        _availablePatterns.Add(XO_1);
        var wall_1 = new WallAttackPattern(enemy, _waitingProjectilePool);
        _availablePatterns.Add(wall_1);
        var follow_1 = new FollowAttackPattern(enemy, _basicProjectilePool);
        _availablePatterns.Add(follow_1);
    }

    public void SetAttackPattern(EnemyAttackPattern pattern, EnemyAttackPatternConfig config)
    {
        _currentAttackPattern?.StopPattern();
        if (pattern == null && config == null)
        {
            SetRandomAttackPattern();
            return;
        }

        if (pattern != null)
        {
            _currentAttackPattern = pattern;
        }
        else
        {
            int index = Random.Range(0, _availablePatterns.Count);
            _currentAttackPattern = _availablePatterns[index];
        }

        if (config != null)
        {
            _currentAttackPattern.Initialize(config);
        }
        else
        {
            SetAttackPatternConfig(pattern);
        }
    }

    private void SetRandomAttackPattern()
    {
        int index = Random.Range(0, _availablePatterns.Count);

        _currentAttackPattern = _availablePatterns[index];
        switch (_currentAttackPattern)
        {
            case LineAttackPattern line:
                line.Initialize(RandomLineAttackConfig());
                break;

            case ZigZagAttackPattern zigzag:
                zigzag.Initialize(RandomZigZagAttackConfig());
                break;

            case XOAttackPattern xo:
                xo.Initialize(RandomXOAttackConfig());
                break;
            case WallAttackPattern wall:
                wall.Initialize(new WallAttackPatternConfig { Angle = Random.Range(0, 360)});
                break;

            case FollowAttackPattern follow:
                follow.Initialize(new FollowAttackPatternConfig
                {
                    NumberOfAttack = Random.Range(2, 6),
                    Interval = 0.2f,
                    TargetTransform = _playerTransform
                });
                break;

            default:
                _currentAttackPattern.Initialize();
                break;
        }
    }

    private void SetAttackPatternConfig(EnemyAttackPattern pattern)
    {
        var matchingPattern = _availablePatterns.Find(p => p.GetType() == pattern.GetType());

        if (matchingPattern != null)
        {
            _currentAttackPattern = matchingPattern;
        }
        else
        {
            _currentAttackPattern = pattern;
        }
        switch (_currentAttackPattern)
        {
            case LineAttackPattern line:
                line.Initialize(RandomLineAttackConfig());
                break;

            case ZigZagAttackPattern zigzag:
                zigzag.Initialize(RandomZigZagAttackConfig());
                break;

            case XOAttackPattern xo:
                xo.Initialize(RandomXOAttackConfig());
                break;
            case WallAttackPattern wall:
                wall.Initialize(new WallAttackPatternConfig { Angle = Random.Range(0, 360) });
                break;

            case FollowAttackPattern follow:
                follow.Initialize(new FollowAttackPatternConfig
                {
                    NumberOfAttack = Random.Range(2, 6),
                    Interval = 0.2f,
                    TargetTransform = _playerTransform
                });
                break;

            default:
                _currentAttackPattern.Initialize();
                break;
        }
    }

    public bool IsAttackFinished()
    {
        if (_currentAttackPattern == null || _currentAttackPattern.IsFinished)
            return true;

        return false;
    }
}
