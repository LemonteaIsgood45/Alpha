using UnityEngine;

public class BasicProjectile : Projectile
{
    [SerializeField] private GameObjectEventChannelSO _gameObjectChannel;
    [SerializeField] private Vector3EventChannelSO _explosionVector3EventChannel;
    [SerializeField] private float _lifeTime = 20f;
    [SerializeField] private LayerMask _hitLayerMask;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 50f;
    [SerializeField] private ParticleSystem _explosion;

    private float _currentLifeTime;
    private Vector3 _lastPosition;
    public AnimationCurve SpeedOverTime;

    private void Awake()
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
    }

    private void OnEnable()
    {
        _currentLifeTime = 0;
        _lastPosition = transform.position;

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
            RequestReturn();
            return;
        }
        else
        {
            float currentSpeed = SpeedOverTime.Evaluate(_currentLifeTime);
            _rb.linearVelocity = transform.forward * currentSpeed * _speed;
        }
    }

    private void FixedUpdate()
    {
        if (_currentLifeTime >= _lifeTime)
        {
            RequestReturn();
            return;
        }

        Vector3 currentPosition = transform.position;

        if (Physics.Linecast(_lastPosition, currentPosition, out RaycastHit hit, _hitLayerMask))
        {
            if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(1f, hit.point);
            }
            OnExplosion(hit.point);
            RequestReturn();
        }
    }

    private void RequestReturn()
    {
        if (_gameObjectChannel != null)
        {
            _gameObjectChannel.RaiseEvent(gameObject);
        }
        else
        {
            Debug.Log($"GameObject: {this}, Missing GameObjectEventChannel. BasicProjectile");
        }
    }

    private void OnExplosion(Vector3 position)
    {
        if (_explosionVector3EventChannel != null)
        {
            _explosionVector3EventChannel.RaiseEvent(position);
        }
        else
        {
            Debug.LogWarning($"Basic projectile don't have explosion event channel");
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
