using UnityEngine;

public class BasicEnemyInitialMoveState : BaseEnemyState
{
    public BasicEnemyInitialMoveState(BaseEnemy enemy, Animator animator) : base(enemy, animator) { }

    public override void FixedUpdate()
    {
        enemy.OnMove();
    }

    public override void OnExit()
    {
        enemy.OnStopMove();
    }
}
