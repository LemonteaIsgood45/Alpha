using UnityEngine;

public abstract class Collectible : MonoBehaviour
{
    public abstract void OnCollect();

    public virtual void Deactivate()
    {
        gameObject.SetActive(false);
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            OnCollect();
            Destroy(gameObject);//or return if to pool
        }
    }
}
