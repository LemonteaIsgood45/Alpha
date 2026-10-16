using UnityEngine;

public class BasicProjectile : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannelSO _gameObjectChannel;
    [SerializeField] private float _lifeTime = 20f;
    [SerializeField] private LayerMask _hitLayerMask;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 50f;
    private float _currentLifeTime;
    private Vector3 _lastPosition;

    private void Awake()
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
    }

    private void OnEnable()
    {
        _currentLifeTime = _lifeTime;
        _lastPosition = transform.position;
        _rb.linearVelocity = transform.forward * _speed;
    }

    private void Update()
    {
        _currentLifeTime -= Time.deltaTime;
        if (_currentLifeTime <= 0f)
        {
            RequestReturn();
            return;
        }
    }

    private void FixedUpdate()
    {
        if (_currentLifeTime <= 0f)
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
}
