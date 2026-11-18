using UnityEngine;

public class HealthCollectible : Collectible
{
    [SerializeField] private FloatEventChannelSO _onCollected;
    [SerializeField] private GameObjectEventChannelSO _onReturnToPool;
    [SerializeField] private float _health = 1f;
    [SerializeField] private LayerMask _collectLayer;

    public override void OnCollect()
    {
        if (_onCollected != null)
        {
            _onCollected.RaiseEvent(_health);
        }

        if (_onReturnToPool != null)
        {
            _onReturnToPool.RaiseEvent(gameObject);
        }

        gameObject.SetActive(false);
    }

    public override void OnTriggerEnter(Collider other)
    {
        if ((_collectLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            OnCollect();
            return;
        }
    }
}
