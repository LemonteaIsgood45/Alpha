using UnityEngine;
using UnityEngine.Events;

public class EnemyBasicProjectile : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 70f;
    [SerializeField] private float _lifeTime = 5f;
    [SerializeField] private GameObject _targetRegionPrefab;
    public LayerMask _layerMask;
    private UnityAction<GameObject> _onReturnPool;
    private float _currentLifeTime = 0;
    private Vector3 _targetRegionPosition;

    private void Awake()
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
    }

    private void OnEnable()
    {
        _rb.linearVelocity = transform.forward * _speed;
        _currentLifeTime = _lifeTime;
        GetTargetRegion();
    }

    private void Update()
    {
        _currentLifeTime -= Time.deltaTime;
        if (_currentLifeTime <= 0f)
        {
            ReturnSelf();
            return;
        }
    }

    public void Initialize(UnityAction<GameObject> returnCallback)
    {
        _onReturnPool = returnCallback;
    }

    private void GetTargetRegion()
    {
        if (Physics.Raycast(gameObject.transform.position, gameObject.transform.forward, out RaycastHit hit, 200f, _layerMask))
        {
            _targetRegionPosition = hit.point;
        }
        else
        {
            Debug.Log($"EnemyBasicProjectile: {this}, didn't hit the intented region. Weird!");
        }
    }

    private void SetTargetRegionVisual()
    {
        Instantiate(_targetRegionPrefab);
        _targetRegionPrefab.transform.SetParent(null);
    }

    private void ReturnSelf()
    {
        if (_onReturnPool == null)
        {
            Destroy(this);
        }
        else
        {
            _onReturnPool.Invoke(this.gameObject);
        }
    }
}
