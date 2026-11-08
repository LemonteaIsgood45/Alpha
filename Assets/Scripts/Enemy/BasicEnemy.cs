using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BasicEnemy : BaseEnemy, IDamageable
{
    [SerializeField] public Animator animator;

    [Header("Physics")]
    [SerializeField] public float ArrivalThreshold = 2f;
    [SerializeField] private float _baseSpeed;

    [Header("Particles")]
    [SerializeField] private ParticleSystem _smokeTrailPrefab;
    [SerializeField] private GameObject _explosionEffectPrefab;

    [Header("SO Channels")]
    [SerializeField] private GameObjectEventChannelSO _onDeathEventChannelSO;

    [Header("Curves")]
    public AnimationCurve SegmentEase = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public AnimationCurve MoveTowardNavPointSpeedCurve;

    [SerializeField]
    private float _timeBetweenAttacks = 5.0f;
    private float _attackTimer;
    public LayerMask LayerMask;
    public Vector3 CurrentNavPoint;

    private ObjectPool _basicProjectilePool;
    private ObjectPool _waitingProjectilePool;
    private int _currentHealth;
    private string _name => _enemyData.enemyName;

    private StateMachine _stateMachine;
    private List<IEnemyRegion> enemyRegions;
    private Rigidbody _rb;
    private Transform _playerTransform;
    private EnemyDeathSquenceState _deathState;
    private EnemyAttackState _attackState;
    private MoveTowardNavPoint _moveTowardNavPoint;
    private bool _isAttacking;

    private void Awake()
    {
        _attackTimer = _timeBetweenAttacks;
        _currentHealth = _enemyData.health;
        // Need to change this at the future, this is expensive operation. Also finding stuffs inside an Awake can sometime miss, consider moving it into start.
        // Can change all this to Registry pattern, but deadline is closing in so nah 
        enemyRegions = GameObject.FindObjectsByType<MonoBehaviour>().OfType<IEnemyRegion>().ToList();
        EnemyBasicProjectilePoolManager poolManager = GameObject.FindAnyObjectByType<EnemyBasicProjectilePoolManager>();
        if (poolManager != null)
        {
            _basicProjectilePool = poolManager.GetPoolReference();
        }
        EnemyWaitingProjectilePoolManager poolManager1 = GameObject.FindAnyObjectByType<EnemyWaitingProjectilePoolManager>();
        if (poolManager1 != null)
        {
            _waitingProjectilePool = poolManager1.GetPoolReference();
        }

        _rb = GetComponent<Rigidbody>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;
        }

        CurrentNavPoint = GetRandomDestination();

        _stateMachine = new StateMachine();

        var enemyHoveringState = new EnemyHoveringState(this, animator, _rb);
        var moveTowardNavPoint = new MoveTowardNavPoint(this, animator, _rb, CurrentNavPoint, MoveTowardNavPointSpeedCurve, _baseSpeed, 0.005f);
        var moveBetweenNavPoints = new MoveBetweenNavPoints(this, animator, LayerMask, _rb, CurrentNavPoint, SegmentEase, _baseSpeed);
        var enemyDeateSequence = new EnemyDeathSquenceState(this, animator, _smokeTrailPrefab, _explosionEffectPrefab, _onDeathEventChannelSO);
        var enemyAttackState = new EnemyAttackState(this, animator, _playerTransform, _basicProjectilePool, _waitingProjectilePool);

        At(moveTowardNavPoint, enemyHoveringState, new FuncPredicate(() => Vector3.Distance(transform.position, CurrentNavPoint) < ArrivalThreshold));
        At(enemyHoveringState, enemyAttackState, new FuncPredicate(() => _isAttacking == true));
        At(enemyAttackState, enemyHoveringState, new FuncPredicate(() => _isAttacking == false));

        Any(moveTowardNavPoint, new FuncPredicate(() => _currentHealth > 0 && Vector3.Distance(transform.position, CurrentNavPoint) >= ArrivalThreshold + 1f));
        Any(enemyDeateSequence, new FuncPredicate(() => _currentHealth <= 0));

        _stateMachine.SetState(moveTowardNavPoint);
        _deathState = enemyDeateSequence;
        _attackState = enemyAttackState;
        _moveTowardNavPoint = moveTowardNavPoint;

        _attackState.OnAttackEnded += () =>
        {
            _isAttacking = false;
            _attackTimer = _timeBetweenAttacks;
        };
    }

    private void OnEnable()
    {
        _currentHealth = _enemyData.health;

        if (_rb != null)
        {
            _rb.useGravity = false;
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            transform.rotation = Quaternion.identity;
        }
        _stateMachine.SetState(_moveTowardNavPoint);
    }

    void At(IState From, IState To, IPredicate Condition)
    {
        _stateMachine.AddTransition(From, To, Condition);
    }

    void Any(IState To, IPredicate Condition)
    {
        _stateMachine.AddAnyTransition(To, Condition);
    }
    private void Update()
    {
        _stateMachine.Update();

        if (_stateMachine.GetCurrentState() == (IState)_attackState &&
            _attackState.IsAttackFinished())
        {
            _isAttacking = false;
            _attackTimer = _timeBetweenAttacks;
        }

        HandleAttackTimer();
    }

    private void FixedUpdate()
    {
        _stateMachine.FixedUpdate();
    }
    public override void Attack(EnemyAttackPattern pattern, EnemyAttackPatternConfig config)
    {
        if (_stateMachine.GetCurrentState() == (IState)_deathState)
            return;

        _attackState.SetAttackPattern(pattern, config);
        _isAttacking = true;
    }

    private void HandleAttackTimer()
    {
        if (_isAttacking ||
            _stateMachine.GetCurrentState() == (IState)_deathState)
            return;

        _attackTimer -= Time.deltaTime;

        if (_attackTimer <= 0f)
        {
            _isAttacking = true;
            Debug.Log("Attacking!");
        }
    }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        _currentHealth -= (int) amount;
        Debug.Log($"The enemy: {this} takes {amount} damages!");
    }


    private void OnTriggerEnter(Collider other)
    {
        if (_stateMachine.GetCurrentState() == (IState)_deathState)
        {
            Debug.Log("Contact!");
            _deathState.HandleCollision(other);
        }
        else
        {
            //Maybe add some force
        }
    }

    public Vector3 GetRandomDestination()
    {
        if (enemyRegions == null || enemyRegions.Count == 0)
        {
            Debug.Log("Enemy region is null");
            return transform.position;
        }

        IEnemyRegion randomRegion = enemyRegions[UnityEngine.Random.Range(0, enemyRegions.Count)];

        return randomRegion.GetNavPoint();
    }

    private void OnDestroy()
    {
        _onDeathEventChannelSO.RaiseEvent(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(CurrentNavPoint, ArrivalThreshold);
    }

}
