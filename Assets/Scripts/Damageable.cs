using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] Health playerHealthData;

    public bool isInvulnerable = false;

    private void OnEnable()
    {
        if (playerHealthData == null)
        {
            Debug.Log("Damageable object don't have health");
        }
    }

    public bool Damage(int damage)
    {
        if (!isActiveAndEnabled)
        {
            return false;
        }

        if (isInvulnerable)
        {
            return false;
        }

        playerHealthData.ApplyChange(-damage);

        return false;
    }

}
