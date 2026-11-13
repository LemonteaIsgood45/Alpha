using UnityEngine;
using System.Collections;

public class WaitingEnemyProjectile : Projectile
{
    [Header("Event channels")]
    [SerializeField] private GameObjectEventChannelSO _onReturnTargetIndicator;
    [SerializeField] private GameObjectVector3EventChannelSO _redCubeIndicatorEventChannel;
    [SerializeField] private GameObjectEventChannelSO _onReturnSelf;

    [Header("Layer mask")]
    [SerializeField] private LayerMask _collidingLayer;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private LayerMask _collectLayer;

    [Header("Parameters")]
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 30f;
    [SerializeField] private float _lifeTime = 3f;
    [SerializeField] private int _damage = 1;
    public AnimationCurve SpeedOverTime;
    private float _currentLifeTime = 0;
    private Vector3 _waitingPosition;

    private void Awake()
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
    }

    private void OnEnable()
    {
        _currentLifeTime = 0f;

        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }
    }

    private void Update()
    {
        _currentLifeTime += Time.deltaTime;
        if (_currentLifeTime >= _lifeTime)
        {
            ReturnSelf();
        }
    }

    public override void Initialize(ProjectileData data)
    {
        _waitingPosition = data.WaitingPosition;
    }

    public override void OnStart()
    {
        if (_waitingPosition == null)
        {
            Debug.LogError("Waiting Enemy Projectile: Waiting Position is null, Check if Initialized?");
            return;
        }

        StartCoroutine(OnMove());
    }
    private IEnumerator OnMove()
    {
        while (Vector3.Distance(_rb.position, _waitingPosition) > 0.001f)
        {
            Vector3 targetPosition = Vector3.MoveTowards(
                _rb.position,
                _waitingPosition,
                _speed * Time.fixedDeltaTime
            );

            _rb.MovePosition(targetPosition);

            yield return new WaitForFixedUpdate();
        }
        _rb.MovePosition(_waitingPosition);

        yield return new WaitForSeconds(1);
        _rb.linearVelocity = transform.forward * _speed;
        RaycastTargetRegion();
        yield return null;
    }

    private void RaycastTargetRegion()
    {
        if (Physics.Raycast(gameObject.transform.position, gameObject.transform.forward, out RaycastHit hit, 200f, _targetLayer))
        {
            SetTargetIndicator(hit.point);
        }
        else
        {
            Debug.Log($"EnemyBasicProjectile: {this}, didn't hit the intented region. Weird!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if ((_targetLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            _onReturnTargetIndicator.RaiseEvent(this.gameObject);
        }

        if ((_collectLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            other.TryGetComponent<Damageable>(out Damageable script);
            script.Damage(_damage);
            ReturnSelf();
        }

        if ((_collidingLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            ReturnSelf();
        }
    }

    private void SetTargetIndicator(Vector3 position)
    {
        _redCubeIndicatorEventChannel.RaiseEvent(position, this.gameObject);
    }

    private void ReturnSelf()
    {
        if (_onReturnSelf != null)
        {
            _onReturnTargetIndicator.RaiseEvent(this.gameObject);
            _onReturnSelf.RaiseEvent(this.gameObject);
        }
        else
        {
            Destroy(this);
        }
    }

}
