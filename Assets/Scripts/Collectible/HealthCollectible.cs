using UnityEngine;

public class HealthCollectible : Collectible
{
    [SerializeField] private FloatEventChannelSO _onCollected;
    [SerializeField] private float _health = 1f;
    [SerializeField] private LayerMask _collectLayer;

    public override void OnCollect()
    {
        if (_onCollected != null)
        {
            _onCollected.RaiseEvent(_health);
        }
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
