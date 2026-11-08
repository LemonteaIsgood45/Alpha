public abstract class EnemyAttackPattern
{
    public bool IsFinished { get; set; }
    public abstract void Initialize(EnemyAttackPatternConfig config = null);
    public abstract void ExecutePattern();
    public abstract void StopPattern();
}
