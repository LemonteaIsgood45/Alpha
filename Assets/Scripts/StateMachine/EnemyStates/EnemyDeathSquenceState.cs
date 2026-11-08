using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyDeathSquenceState : BaseEnemyState
{
    private readonly Rigidbody _rb;
    private readonly ParticleSystem _smokeTrailPrefab;
    private readonly GameObject _explosionEffectPrefab;
    private readonly float _crashTorque;
    private readonly float _downwardForce;

    private readonly float _wobbleDuration = 1.2f;
    private readonly float _wobbleSpeed = 25f;
    private readonly float _wobbleAmount = 4f;

    private readonly ParticleSystem _spawnedSmokeTrail;
    private Coroutine _deathCoroutine;
    private bool _hasExploded = false;
    private readonly GameObjectEventChannelSO _onDeathEvent;

    public EnemyDeathSquenceState(
        BaseEnemy enemy,
        Animator animator,
        ParticleSystem smokeTrailPrefab,
        GameObject explosionEffectPrefab,
        GameObjectEventChannelSO onDeathEvent = null,
        float crashTorque = 10f,
        float downwardForce = 15f) : base(enemy, animator)
    {
        _rb = enemy.GetComponent<Rigidbody>();
        _smokeTrailPrefab = smokeTrailPrefab;
        _explosionEffectPrefab = explosionEffectPrefab;
        _onDeathEvent = onDeathEvent;
        _crashTorque = crashTorque;
        _downwardForce = downwardForce;
    }
    public override void OnEnter()
    {
        _hasExploded = false;

        _deathCoroutine = enemy.StartCoroutine(WobbleThenPlummetRoutine());
    }

    private IEnumerator WobbleThenPlummetRoutine()
    {

        if (_rb != null)
        {
            _rb.useGravity = false;
            _rb.linearVelocity = Vector3.zero;
        }

        if (_smokeTrailPrefab != null)
        {
            // stuff with smoke trail
        }

        float wobbleElapsedTime = 0f;

        while (wobbleElapsedTime < _wobbleDuration)
        {
            wobbleElapsedTime += Time.deltaTime;

            float wobbleX = Mathf.Sin(wobbleElapsedTime * _wobbleSpeed) * _wobbleAmount;
            float wobbleY = Mathf.Cos(wobbleElapsedTime * _wobbleSpeed * 0.7f) * (_wobbleAmount * 0.5f);

            Vector3 forwardDrift = enemy.transform.forward * (3f * Time.deltaTime);
            Vector3 wobbleOffset = (enemy.transform.right * wobbleX + enemy.transform.up * wobbleY) * Time.deltaTime;

            if (_rb != null)
            {
                _rb.MovePosition(_rb.position + forwardDrift + wobbleOffset);
            }

            yield return null;
        }

        if (_rb != null)
        {
            _rb.linearVelocity = (enemy.transform.forward * 4f) + (Vector3.down * 4f);

            Vector3 randomTorque = new Vector3(
                Random.Range(-_crashTorque, _crashTorque),
                Random.Range(-_crashTorque, _crashTorque),
                Random.Range(_crashTorque / 2f, _crashTorque)
            );
            _rb.AddTorque(randomTorque, ForceMode.Impulse);
        }

        float plummetElapsedTime = 0f;
        float maxPlummetTime = 5f;

        while (!_hasExploded && plummetElapsedTime < maxPlummetTime)
        {
            plummetElapsedTime += Time.fixedDeltaTime;
            if (_rb != null)
            {
                _rb.AddForce(Vector3.down * _downwardForce, ForceMode.Acceleration);
            }
            yield return new WaitForFixedUpdate();
        }

        if (!_hasExploded)
        {
            Explode(enemy.transform.position);
        }
    }

    public void HandleCollision(Collider other)
    {
        if (_hasExploded) return;
        _hasExploded = true;

        Vector3 hitPoint = other.ClosestPoint(enemy.transform.position);
        Explode(hitPoint);
    }

    private void Explode(Vector3 contactPoint)
    {
        if (_explosionEffectPrefab != null)
        {
            Object.Instantiate(_explosionEffectPrefab, contactPoint, Quaternion.identity);
        }

        if (_spawnedSmokeTrail != null)
        {
            _spawnedSmokeTrail.transform.SetParent(null);
            var main = _spawnedSmokeTrail.main;
            main.stopAction = ParticleSystemStopAction.Destroy;
            _spawnedSmokeTrail.Stop();
        }

        if (_deathCoroutine != null)
        {
            enemy.StopCoroutine(_deathCoroutine);
        }

        if (enemy != null)
        {
            if (_onDeathEvent != null)
            {
                _onDeathEvent.RaiseEvent(enemy.gameObject);
            }
            else
            {
                Debug.Log("Enemy Destroyed");
                Object.Destroy(enemy.gameObject);
            }
        }
    }

    public override void OnExit()
    {
        if (_deathCoroutine != null) enemy.StopCoroutine(_deathCoroutine);

        _deathCoroutine = null;
        _hasExploded = false;
    }

    public override void FixedUpdate()
    {
        // stuff
    }


    public override void Update()
    {
        // stuff
    }
}
