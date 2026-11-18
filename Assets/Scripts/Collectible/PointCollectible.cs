using UnityEngine;

public class PointCollectible : Collectible
{
    [SerializeField] private int point;
    [SerializeField] private GameObjectEventChannelSO _onReturnToPool;

    public override void OnCollect()
    {
        Debug.Log("Player collected a coin");
        ScoreManager.instance.AddScore(point, ScoreSource.Coin);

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
