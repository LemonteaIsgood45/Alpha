using UnityEngine;

[CreateAssetMenu(menuName = "Tunnel/Spawn/Enemy", fileName = "EnemyStrategy")]
public class EnemySpawnConfigSO : SpawnStrategyConfigSO
{
    public float length = 3000f;
    public float enemyInterval = 400f;

    public override SpawnObstacleStrategy Create(SpawnContext ctx)
    {
        return new EnemySpawnStrategy(
            enemyPool: ctx.EnemyPool,
            activeEnemies: ctx.ActiveEnemies,
            length: length,
            enemyInterval: enemyInterval,
            attackInterval: ctx.AttackInterval);
    }
}