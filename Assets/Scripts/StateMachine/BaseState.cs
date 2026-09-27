using UnityEngine;

public abstract class BaseState : IState
{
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
