using UnityEngine;

public class MoveTowardNavPoint : BaseEnemyState
{
    public MoveTowardNavPoint(BaseEnemy enemy, Animator animator) : base(enemy, animator) {}

    public override void FixedUpdate()
    {
        enemy.OnMove();
    }

    public override void OnExit()
    {
        enemy.OnStopMove();
    }
}
