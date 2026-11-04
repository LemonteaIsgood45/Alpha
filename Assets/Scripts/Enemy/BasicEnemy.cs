using System.Collections;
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
    public LayerMask LayerMask;
    public Vector3 CurrentNavPoint;

    private ObjectPool _basicProjectilePool;
    private int _currentHealth;
    private string _name => _enemyData.enemyName;

    private StateMachine _stateMachine;
    private List<IEnemyRegion> enemyRegions;
    private EnemyDeathSquenceState _deathState;
    private Rigidbody _rb;
    private Transform _playerTransform;

    private void Awake()
    {
        _currentHealth = _enemyData.health;
        // Need to change this at the future, this is expensive operation
        enemyRegions = GameObject.FindObjectsByType<MonoBehaviour>().OfType<IEnemyRegion>().ToList();
        EnemyBasicProjectilePoolManager poolManager = GameObject.FindAnyObjectByType<EnemyBasicProjectilePoolManager>();
        if (poolManager != null)
        {
            _basicProjectilePool = poolManager.GetPoolReference();
        }
        _rb = GetComponent<Rigidbody>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;
        }

        CurrentNavPoint = GetRandomDestination();

        _stateMachine = new StateMachine();

        var enemyHoveringState = new EnemyHoveringState(this, animator, _rb, _basicProjectilePool, _playerTransform);
        var moveTowardNavPoint = new MoveTowardNavPoint(this, animator, _rb, CurrentNavPoint, MoveTowardNavPointSpeedCurve, _baseSpeed, ArrivalThreshold);
        var moveBetweenNavPoints = new MoveBetweenNavPoints(this, animator, this, LayerMask, _rb, CurrentNavPoint, SegmentEase, _baseSpeed);
        var enemyDeateSequence = new EnemyDeathSquenceState(this, animator, _smokeTrailPrefab, _explosionEffectPrefab, _onDeathEventChannelSO);

        At(moveTowardNavPoint, enemyHoveringState, new FuncPredicate(() => Vector3.Distance(transform.position, CurrentNavPoint) < ArrivalThreshold));
        Any(moveTowardNavPoint, new FuncPredicate(() => Vector3.Distance(transform.position, CurrentNavPoint) >= ArrivalThreshold + 1f));
        Any(enemyDeateSequence, new FuncPredicate(() => _currentHealth <= 0));

        _stateMachine.SetState(moveTowardNavPoint);
        _deathState = enemyDeateSequence;
    }

    private void OnEnable()
    {
        _currentHealth = _enemyData.health;
    }

    void At(IState From, IState To, IPredicate Condition)
    {
        _stateMachine.AddTransition(From, To, Condition);
    }

    void Any(IState To, IPredicate Condition)
    {
        _stateMachine.AddAnyTransition(To, Condition);
    }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        _currentHealth -= (int) amount;
        Debug.Log($"The enemy: {this} takes {amount} damages!");
    }

    private void Update()
    {
        _stateMachine.Update(); 
    }

    private void FixedUpdate()
    {
        _stateMachine.FixedUpdate();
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
