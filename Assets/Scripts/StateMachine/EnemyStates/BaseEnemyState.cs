using UnityEngine;

public class BaseEnemyState : IState
{
    protected readonly BaseEnemy enemy;
    protected readonly Animator animator;

    public BaseEnemyState(BaseEnemy enemy, Animator animator)
    {
        this.enemy = enemy;
        this.animator = animator;
    }
    public virtual void FixedUpdate()
    {
        // stuff
    }

    public virtual void OnEnter()
    {
        // stuff
    }

    public virtual void OnExit()
    {
        // stuff
    }

    public virtual void Update()
    {
        // stuff
    }
}
