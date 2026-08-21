using UnityEngine;

public class CoinPoolManager : MonoBehaviour
{
    public static CoinPoolManager instance;

    private ObjectPool pool;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance);
            return;
        }
        instance = this;
    }

    private void Start()
    {
        pool = GetComponent<ObjectPool>();
        if (pool == null)
        {
            Debug.Log("There is no coin pool");
        }
    }

    public GameObject GetCoin()
    {
        GameObject coin = pool.GetObject();
        return coin;
    }

    public void ReturnCoin(GameObject coin)
    {
        pool.ReturnObject(coin);
    }
}
