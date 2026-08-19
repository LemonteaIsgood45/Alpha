using UnityEngine;

public class PointCollectible : Collectible
{
    [SerializeField] private int point;

    public override void OnCollect()
    {
        ScoreManager.instance.AddScore(point);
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
