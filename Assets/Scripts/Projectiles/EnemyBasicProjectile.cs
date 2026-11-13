using UnityEngine;

public class EnemyBasicProjectile : Projectile
{
    [Header("Event channels")]
    [SerializeField] private GameObjectEventChannelSO _onReturnTargetIndicator;
    [SerializeField] private GameObjectVector3EventChannelSO _redCubeIndicatorEventChannel;
    [SerializeField] private GameObjectEventChannelSO _onReturnSelf;

    [Header("Layer masks")]
    [SerializeField] private LayerMask _collidingLayer;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private LayerMask _collectLayer;

    [Header("Parameters")]
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 50f;
    [SerializeField] private float _lifeTime = 5f;
    [SerializeField] private int _damage = 1;
    public AnimationCurve SpeedOverTime;
    private float _currentLifeTime = 0;

    private void Awake()
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
    }

    private void OnEnable()
    {
        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        _rb.linearVelocity = transform.forward * _speed;
        _currentLifeTime = 0;
        RaycastTargetRegion();
    }

    private void Update()
    {
        _currentLifeTime += Time.deltaTime;
        if (_currentLifeTime >= _lifeTime)
        {
            ReturnSelf();
        }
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
            return;
        }

        if ((_collidingLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            ReturnSelf();
            return;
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

    public override void Initialize(ProjectileData data)
    {
        throw new System.NotImplementedException();
    }

    public override void OnStart()
    {
        throw new System.NotImplementedException();
    }
}
