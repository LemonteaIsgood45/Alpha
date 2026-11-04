using UnityEngine;
using UnityEngine.Events;

public class EnemyBasicProjectile : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _speed = 50f;
    [SerializeField] private float _lifeTime = 5f;
    [SerializeField] private GameObjectEventChannelSO _onReturnTargetIndicator;
    [SerializeField] private GameObjectVector3EventChannelSO _redCubeIndicatorEventChannel;
    [SerializeField] private GameObjectEventChannelSO _onReturnSelf;
    public LayerMask _layerMask;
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
        if (Physics.Raycast(gameObject.transform.position, gameObject.transform.forward, out RaycastHit hit, 200f, _layerMask))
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
        if (other.gameObject.layer == 10)
        {
            _onReturnTargetIndicator.RaiseEvent(this.gameObject);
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
