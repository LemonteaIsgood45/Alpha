using UnityEngine;

public class EnemyBasicProjectilePoolManager : MonoBehaviour
{
    [SerializeField] private ObjectPool _enenmyBasicProjectilePool;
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
        return _enenmyBasicProjectilePool;
    }

    private void OnReturn(GameObject projectile)
    {
        _enenmyBasicProjectilePool.ReturnObject(projectile);
        projectile.SetActive(false);
    }
}
