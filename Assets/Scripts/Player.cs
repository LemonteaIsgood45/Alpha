using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    Damageable damageable;

    InvincibleEnable invincibleEnable;

    private void Awake()
    {
        damageable = GetComponent<Damageable>();
        invincibleEnable = GetComponent<InvincibleEnable>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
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
