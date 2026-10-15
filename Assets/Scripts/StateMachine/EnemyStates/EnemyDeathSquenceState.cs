using UnityEngine;

public class EnemyDeathSquenceState : BaseEnemyState
{
    private readonly Rigidbody _rb;
    private readonly ParticleSystem _smokeTrailPrefab;
    private readonly GameObject _explosionEffectPrefab;
    private readonly float _crashTorque;
    private readonly float _downwardForce;

    private ParticleSystem _spawnedSmokeTrail;
    private bool _hasExploded = false;

    public EnemyDeathSquenceState(
        BaseEnemy enemy,
        Animator animator,
        ParticleSystem smokeTrailPrefab,
        GameObject explosionEffectPrefab,
        float crashTorque = 10f,
        float downwardForce = 15f) : base(enemy, animator)
    {
        _rb = enemy.GetComponent<Rigidbody>();
        _smokeTrailPrefab = smokeTrailPrefab;
        _explosionEffectPrefab = explosionEffectPrefab;
        _crashTorque = crashTorque;
        _downwardForce = downwardForce;
    }
    public override void OnEnter()
    {
        // stuff
    }

    public override void OnExit()
    {
        // stuff
    }

    public override void FixedUpdate()
    {
        // stuff
    }


    public override void Update()
    {
        // stuff
    }

    public void HandleCollision(Collision collision)
    {

    }
}
