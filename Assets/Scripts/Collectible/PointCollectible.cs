using UnityEngine;

public class PointCollectible : Collectible
{
    [SerializeField] private int point;

    public override void OnCollect()
    {
        Debug.Log("Player collected a coin");
        ScoreManager.instance.AddScore(point, ScoreSource.Coin);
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
