using UnityEngine;

public class ShieldCollectible : Collectible
{
    [SerializeField] private FloatEventChannelSO _onCollected;
    [SerializeField] private float _duration = 5f;
    [SerializeField] private LayerMask _collectLayer;

    public override void OnCollect()
    {
        if (_onCollected != null)
        {
            _onCollected.RaiseEvent(_duration);
        }
    }

    public override void OnTriggerEnter(Collider other)
    {
        if ((_collectLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            OnCollect();
        }
    }
}
