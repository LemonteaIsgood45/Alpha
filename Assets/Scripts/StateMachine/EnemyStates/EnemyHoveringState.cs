using UnityEngine;

public class EnemyHoveringState : BaseEnemyState
{
    public EnemyHoveringState(
        BaseEnemy enemy, 
        Animator animator,
        Rigidbody rb,
        ObjectPool projectilePool = null, 
        Transform playerTransform = null) : base(enemy, animator) 
    {
        this._rb = rb;
        this._projectilePool = projectilePool;
        this._playerTransform = playerTransform;
    }

    public readonly float VerticalAmplitude = 0.5f; 
    public readonly float VerticalFrequency = 1.5f;

    public readonly float HorizontalRadius = 0.3f;
    public readonly float HorizontalFrequency = 1.0f;

    [Header("Rotational Tilt")]
    public float TiltAngle = 5.0f;         

    private Vector3 _hoverPoint;
    private float _startTime;

    private readonly float _minAttackDelay = 2.0f;
    private readonly float _maxAttackDelay = 5.0f;
    private float _attackTimer = 0;
    private readonly ObjectPool _projectilePool;
    private readonly Transform _playerTransform;
    private readonly Rigidbody _rb;

    public override void OnEnter()
    {
        _hoverPoint = enemy.transform.position;
        _startTime = Time.time;
        ResetAttackTimer();
    }

    public override void Update()
    {
        _attackTimer -= Time.deltaTime;
        if (_attackTimer <= 0 && _projectilePool != null)
        {
            Vector3 direction = (_playerTransform.position - enemy.gameObject.transform.position).normalized;
            GameObject projectile = _projectilePool.GetObject();
            projectile.transform.position = enemy.gameObject.transform.position;
            projectile.transform.rotation = Quaternion.LookRotation(direction);
            projectile.SetActive(true);

            ResetAttackTimer();
        }
    }
    
    public override void FixedUpdate()
    {
        float elapsedTime = Time.time - _startTime;

        float offsetY = Mathf.Sin(elapsedTime * VerticalFrequency) * VerticalAmplitude;
        float offsetX = Mathf.Cos(elapsedTime * HorizontalFrequency) * HorizontalRadius;
        float offsetZ = Mathf.Sin(elapsedTime * HorizontalFrequency) * HorizontalRadius;

        Vector3 targetPosition = _hoverPoint + new Vector3(offsetX, offsetY, offsetZ);

        Vector3 requiredVelocity = (targetPosition - enemy.transform.position) / Time.fixedDeltaTime;
        _rb.linearVelocity = requiredVelocity;

        float tiltX = Mathf.Sin(elapsedTime * HorizontalFrequency) * TiltAngle;
        float tiltZ = Mathf.Cos(elapsedTime * HorizontalFrequency) * TiltAngle;

        Quaternion targetRotation = Quaternion.Euler(tiltX, 0f, tiltZ);
        _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, targetRotation, Time.fixedDeltaTime * 5f));
    }

    private void ResetAttackTimer()
    {
        _attackTimer = Random.Range(_minAttackDelay, _maxAttackDelay);
    }
}
