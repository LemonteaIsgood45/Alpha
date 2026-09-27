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

    public void Damage(int damage)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (isInvulnerable)
        {
            return ;
        }

        playerHealthData.ApplyChange(-damage);

        return;
    }

}
