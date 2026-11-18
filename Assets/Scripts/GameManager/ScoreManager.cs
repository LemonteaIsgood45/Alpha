using System;
using System.Collections;
using UnityEngine;

public enum ScoreSource
{
    PassiveDistance,
    Coin,
    EnemyKill,
}

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public struct ScoreBreakdown
    {
        public float finalScore;
        public float passiveScore;
        public float coinScore;
        public float bonusScore;
        public float enemyScore;

    }

    [SerializeField] public float baseScoreIncreaseRate = 10f;
    [SerializeField] private GameObjectEventChannelSO _onEnemyDeath;
    [SerializeField] private float _enemyScore = 1000f;

    private float multiplier = 1f;

    public event Action<float> onMultiplierChange;

    ScoreBreakdown sessionScoreBreakdown;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance);
            return;
        }
        instance = this;
        sessionScoreBreakdown = new ScoreBreakdown();
    }

    private void OnEnable()
    {
        if (_onEnemyDeath != null)
        {
            _onEnemyDeath.OnEventRaised += OnEnemyDeath;
        }
    }

    private void OnDisable()
    {
        if (_onEnemyDeath != null)
        {
            _onEnemyDeath.OnEventRaised -= OnEnemyDeath;
        }
    }

    public float GetScore()
    {
        return sessionScoreBreakdown.finalScore;
    }

    public float GetMultiplier()
    {
        return multiplier;
    }

    public void AddScore(float point, ScoreSource source)
    {
        switch (source)
        {
            case ScoreSource.PassiveDistance:
                sessionScoreBreakdown.passiveScore += point;
                sessionScoreBreakdown.bonusScore += point * multiplier - point;
                break;
            case ScoreSource.Coin:
                sessionScoreBreakdown.coinScore += point;
                break;
                // Add other cases as needed
        }
        sessionScoreBreakdown.finalScore += point * multiplier;
    }

    public void DeductScore(float point)
    {
        sessionScoreBreakdown.finalScore -= point;
    }

    public void SetMultiplier(float multiplier)
    {
        this.multiplier = multiplier;
        onMultiplierChange?.Invoke(multiplier);
    }

    public void ResetMultiplier()
    {
        multiplier = 1f;
        onMultiplierChange?.Invoke(multiplier);
    }

    public void ApplyTemporaryMultiplier(float multiplier, float duration)
    {
        StartCoroutine(MultiplierRoutine(multiplier, duration));
    }

    private IEnumerator MultiplierRoutine(float multiplier, float duration)
    {
        SetMultiplier(multiplier);
        yield return new WaitForSeconds(duration);
        ResetMultiplier();
    }

    public ScoreBreakdown GetScoreBreakdown()
    {
        return sessionScoreBreakdown;
    }

    private void OnEnemyDeath(GameObject gameObject)
    {
        AddScore(_enemyScore, ScoreSource.EnemyKill);
    }
}
