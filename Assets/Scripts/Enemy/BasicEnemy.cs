using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BasicEnemy : BaseEnemy
{
    [SerializeField] public Animator animator;

    [Header("Enemy Data")]
    private int _currentHealth;
    private string _name => _enemyData.enemyName;

    [Header("Physics")]
    public float CheckDistance = 10f;
    public float ArrivalThreshold = 2f;

    private LayerMask _layerMask;
    private Collider[] _onMoveHitBuffer = new Collider[10];

    [Header("State machine")]
    public float ChangeMoveDirectionAngle = 30;
    public Vector3 CurrentNavPoint;
    public float SegmentDuration = 1.0f;
    public AnimationCurve SegmentEase = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private StateMachine _stateMachine;
    private List<IEnemyRegion> enemyRegions;

    private Coroutine _OnMoveZigZagRoutine;

    private void Awake()
    {
        _currentHealth = _enemyData.health;
        // Need to change this at the future, this is expensive operation
        enemyRegions = UnityEngine.Object.FindObjectsByType<MonoBehaviour>().OfType<IEnemyRegion>().ToList();
        Rb = GetComponent<Rigidbody>();

        _layerMask = LayerMask.GetMask("Enemy");
        CurrentNavPoint = GetRandomDestination();

        _stateMachine = new StateMachine();

        var enemyHoveringState = new EnemyHoveringState(this, animator);
        var moveTowardNavPoint = new MoveTowardNavPoint(this, animator);

        At(moveTowardNavPoint, enemyHoveringState, new FuncPredicate(() => Vector3.Distance(transform.position, CurrentNavPoint) < ArrivalThreshold));
        Any(moveTowardNavPoint, new FuncPredicate(() => Vector3.Distance(transform.position, CurrentNavPoint) >= ArrivalThreshold + 1f));

        _stateMachine.SetState(moveTowardNavPoint);
    }

    void At(IState From, IState To, IPredicate Condition)
    {
        _stateMachine.AddTransition(From, To, Condition);
    }

    void Any(IState To, IPredicate Condition)
    {
        _stateMachine.AddAnyTransition(To, Condition);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("projectile"))
        {
            //take damage or somthing
        }
    }

    public void TakeDamage(int value)
    {
        _currentHealth -= value;
        if (_currentHealth <= 0)
        {
            //Destroy this or return to pool if implemented
        }
    }

    private void Update()
    {
        _stateMachine.Update();   
    }

    private void FixedUpdate()
    {
        _stateMachine.FixedUpdate();
    }

    public override void OnMove()
    {
        if (_OnMoveZigZagRoutine == null)
        {
            _OnMoveZigZagRoutine = StartCoroutine(OnMoveZigZag());
        }
    }

    public override void OnStopMove()
    {
        if (_OnMoveZigZagRoutine != null)
        {
            StopCoroutine(_OnMoveZigZagRoutine);
            _OnMoveZigZagRoutine = null;
            Rb.linearVelocity = Vector3.zero;
        }
    }

    private IEnumerator OnMoveZigZag()
    {
        while (Vector3.Distance(transform.position, CurrentNavPoint) >= ArrivalThreshold)
        {
            Vector3 segmentStart = transform.position;
            Vector3 segmentEnd;

            if (Vector3.Distance(segmentStart, CurrentNavPoint) <= CheckDistance)
            {
                segmentEnd = CurrentNavPoint;
            }
            else
            {
                Vector3 moveDir = GetMoveDirection();
                segmentEnd = segmentStart + (moveDir * CheckDistance);
            }

            float elapsedTime = 0f;

            while (elapsedTime < SegmentDuration)
            {
                elapsedTime += Time.fixedDeltaTime;
                float t = Mathf.Clamp01(elapsedTime / SegmentDuration);

                float currentEasedT = SegmentEase.Evaluate(t);
                float nextEasedT = SegmentEase.Evaluate(Mathf.Clamp01((elapsedTime + Time.fixedDeltaTime) / SegmentDuration));

                Vector3 currentPos = Vector3.Lerp(segmentStart, segmentEnd, currentEasedT);
                Vector3 nextPos = Vector3.Lerp(segmentStart, segmentEnd, nextEasedT);

                Vector3 requiredVelocity = (nextPos - currentPos) / Time.fixedDeltaTime;

                Rb.linearVelocity = requiredVelocity;

                yield return new WaitForFixedUpdate();
            }

            Rb.linearVelocity = Vector3.zero;
        }
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 directionToTarget = (CurrentNavPoint - transform.position).normalized;
        Vector3 center = transform.position + (directionToTarget * CheckDistance / 2);
        Vector3 halfExtend = new Vector3(2, 2, CheckDistance / 2);

        int hits = Physics.OverlapBoxNonAlloc(center, halfExtend, _onMoveHitBuffer, transform.rotation, _layerMask);

        if (hits == 0)
        {
            return directionToTarget;
        }

        List<Vector3> candidateAngles = new List<Vector3>
        {
            new Vector3(0, -ChangeMoveDirectionAngle, 0),
            new Vector3(0, ChangeMoveDirectionAngle, 0),
            new Vector3(-ChangeMoveDirectionAngle, 0, 0),
            new Vector3(ChangeMoveDirectionAngle, 0, 0),
        };

        Quaternion originalRot = Quaternion.LookRotation(directionToTarget);

        List<Vector3> clearDirections = new List<Vector3>();

        foreach (var angle in candidateAngles)
        {
            Quaternion rotation = originalRot * Quaternion.Euler(angle);

            Vector3 rotCenter = transform.position + (rotation * Vector3.forward * (CheckDistance / 2));

            int hit = Physics.OverlapBoxNonAlloc(rotCenter, halfExtend, _onMoveHitBuffer, rotation, _layerMask);
            Debug.Log($"Hits: {hit}, {_onMoveHitBuffer.GetType()}");

            if (hit <= 0)
            {
                clearDirections.Add(rotation * Vector3.forward);
            }
        }

        if (clearDirections.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, clearDirections.Count);
            return clearDirections[index];
        }
        return directionToTarget;
    }

    public Vector3 GetRandomDestination()
    {
        if (enemyRegions == null || enemyRegions.Count == 0)
        {
            Debug.Log("Enemy region is null");
            return transform.position;
        }

        IEnemyRegion randomRegion = enemyRegions[UnityEngine.Random.Range(0, enemyRegions.Count)];

        if (randomRegion.NavPoints == null || randomRegion.NavPoints.Count == 0)
        {
            Debug.Log("Random enemy region is null");
            return transform.position;
        }

        int randomIndex = UnityEngine.Random.Range(0, randomRegion.NavPoints.Count);
        return randomRegion.NavPoints[randomIndex];
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(CurrentNavPoint, ArrivalThreshold);
    }
}
