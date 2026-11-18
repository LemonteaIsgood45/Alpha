using System.Collections;
using UnityEngine;

public class PointMultiplierColiectible : Collectible
{
    [SerializeField] private GameObjectEventChannelSO _onReturnToPool;
    [SerializeField] private float multiplier;
    [SerializeField] private float duration;

    public override void OnCollect()
    {
        ScoreManager.instance.ApplyTemporaryMultiplier(multiplier, duration);

        if (_onReturnToPool != null)
        {
            _onReturnToPool.RaiseEvent(gameObject);
        }

        gameObject.SetActive(false);
    }

    public override void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            OnCollect();
        }
    }
}
