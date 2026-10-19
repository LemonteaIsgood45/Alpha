using UnityEngine;

public class EnemyHoveringState : BaseEnemyState
{
    public EnemyHoveringState(BaseEnemy enemy, Animator animator, ObjectPool projectilePool = null, Transform playerTransform = null) : base(enemy, animator) 
    {
        this._projectilePool = projectilePool;
        this._playerTransform = playerTransform;
    }

    [Header("Swaying (Vertical Circle)")]
    public float VerticalAmplitude = 0.5f; 
    public float VerticalFrequency = 1.5f;

    [Header("Swaying (Horizontal Circle)")]
    public float HorizontalRadius = 0.3f;
    public float HorizontalFrequency = 1.0f;

    [Header("Rotational Tilt")]
    public float TiltAngle = 5.0f;         

    private Vector3 _hoverPoint;
    private float _startTime;

    private float _minAttackDelay = 2.0f;
    private float _maxAttackDelay = 5.0f;
    private float _attackTimer = 0;
    private ObjectPool _projectilePool;
    private Transform _playerTransform;

    public override void OnEnter()
    {
        _hoverPoint = enemy.transform.position;
        _startTime = Time.time;
        ResetAttackTimer();
    }

    public override void Update()
    {
        _attackTimer -= Time.deltaTime;
        if (_attackTimer <= 0)
        {
            //attack script
            Vector3 direction = (_playerTransform.position - enemy.gameObject.transform.position).normalized;
            GameObject projectile = _projectilePool.GetObject();

            EnemyBasicProjectile proj = projectile.GetComponent<EnemyBasicProjectile>();
            proj.Initialize(ReturnToPool);
            proj.gameObject.transform.position = enemy.gameObject.transform.position;
            proj.gameObject.transform.rotation = Quaternion.LookRotation(direction);
            proj.gameObject.SetActive(true);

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
        enemy.Rb.linearVelocity = requiredVelocity;

        float tiltX = Mathf.Sin(elapsedTime * HorizontalFrequency) * TiltAngle;
        float tiltZ = Mathf.Cos(elapsedTime * HorizontalFrequency) * TiltAngle;

        Quaternion targetRotation = Quaternion.Euler(tiltX, 0f, tiltZ);
        enemy.Rb.MoveRotation(Quaternion.Slerp(enemy.Rb.rotation, targetRotation, Time.fixedDeltaTime * 5f));
    }

    private void ResetAttackTimer()
    {
        _attackTimer = Random.Range(_minAttackDelay, _maxAttackDelay);
    }

    public void ReturnToPool(GameObject proj)
    {
        proj.gameObject.SetActive(false);
        _projectilePool.ReturnObject(proj);
    }
}
