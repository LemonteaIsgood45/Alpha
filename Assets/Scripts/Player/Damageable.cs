using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] Health playerHealthData;
    [SerializeField] private FloatEventChannelSO _onCollectHealth;
    [SerializeField] private VoidEventChannelSO _onPlayerTakeDamage;
    [SerializeField] private VoidEventChannelSO _onPlayerDeath;

    public bool isInvulnerable = false;

    private void OnEnable()
    {
        if (playerHealthData == null)
        {
            Debug.Log("Damageable object don't have health");
        }

        if (_onCollectHealth != null)
        {
            _onCollectHealth.OnEventRaised += Heal;
        }
    }

    private void OnDisable()
    {
        if (_onCollectHealth != null)
        {
            _onCollectHealth.OnEventRaised -= Heal;
        }
    }

    private void Update()
    {
        if (playerHealthData != null && _onPlayerDeath != null)
        {
            if (playerHealthData.currentHealth <= 0)
            {
                _onPlayerDeath.RaiseEvent();
            }
        }
    }

    public void Damage(int damage)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (isInvulnerable)
        {
            return;
        }

        playerHealthData.ApplyChange(-damage);
        _onPlayerTakeDamage.RaiseEvent();
        return;
    }

    public void Heal(float amount)
    {
        playerHealthData.ApplyChange((int)amount);
    }
}
