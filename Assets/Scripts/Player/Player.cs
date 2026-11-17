using UnityEngine;

public class Player : MonoBehaviour
{
    Damageable damageable;
    InvincibleEnable invincibleEnable;

    [SerializeField] private LayerMask _damageCollideLayer;

    private void Awake()
    {
        damageable = GetComponent<Damageable>();
        invincibleEnable = GetComponent<InvincibleEnable>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if ((_damageCollideLayer.value & (1 << collision.gameObject.layer)) != 0)
        {
            if (damageable.isInvulnerable) return;
            Debug.Log("take Damage");
            if (damageable.isActiveAndEnabled)
            {
                damageable.Damage(1);
                invincibleEnable.OnInvincible();
            }
        }
    }
}
