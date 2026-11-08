using UnityEngine;

public class EnemyWaitingProjectilePoolManager : MonoBehaviour
{
    [SerializeField] private ObjectPool _enenmyWaitingProjectilePool;
    [SerializeField] private GameObjectEventChannelSO _onReturnToPool;

    private void OnEnable()
    {
        if (_onReturnToPool != null)
        {
            _onReturnToPool.OnEventRaised += OnReturn;
        }
    }

    private void OnDisable()
    {
        if (_onReturnToPool != null)
        {
            _onReturnToPool.OnEventRaised += OnReturn;
        }
    }

    public ObjectPool GetPoolReference()
    {
        return _enenmyWaitingProjectilePool;
    }

    private void OnReturn(GameObject projectile)
    {
        _enenmyWaitingProjectilePool.ReturnObject(projectile);
        projectile.SetActive(false);
    }
}
