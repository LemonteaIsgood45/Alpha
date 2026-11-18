using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour
{
    [SerializeField] protected EnemyData _enemyData;

    public abstract void Attack(EnemyAttackPattern pattern = null, EnemyAttackPatternConfig config = null);
    public abstract void SelfDestruct();
}
