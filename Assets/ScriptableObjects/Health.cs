using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class Health : ScriptableObject
{
    public int maxHealth;
    public int currentHealth;
    public event Action<int, int> OnHealthChange;
    private void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public void SetValue(int val)
    {
        currentHealth = Mathf.Clamp(val, 0, maxHealth);
        OnHealthChange?.Invoke(currentHealth, maxHealth);
    }

    public void ApplyChange(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        OnHealthChange?.Invoke(currentHealth, maxHealth);
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        OnHealthChange?.Invoke(currentHealth, maxHealth);
    }
}
