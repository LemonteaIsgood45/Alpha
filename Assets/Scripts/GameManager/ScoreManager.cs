using System.Collections;
using UnityEngine;
using UnityEngine.Events;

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
        public float enemyScore;
        public float bonusScore;
    }

    [SerializeField] public float baseScoreIncreaseRate = 10f;
    [SerializeField] private GameObjectEventChannelSO _onEnemyDeath;
    [SerializeField] private float _enemyScore = 1000f;

    private float multiplier = 1f;
    private Coroutine multiplierCoroutine;

    public event UnityAction<float> onMultiplierChange;

    private ScoreBreakdown sessionScoreBreakdown;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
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
                break;
            case ScoreSource.Coin:
                sessionScoreBreakdown.coinScore += point;
                break;
            case ScoreSource.EnemyKill:
                sessionScoreBreakdown.enemyScore += point;
                break;
        }

        float gained = point * multiplier;
        sessionScoreBreakdown.bonusScore += gained - point;
        sessionScoreBreakdown.finalScore += gained;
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
        if (multiplierCoroutine != null)
        {
            StopCoroutine(multiplierCoroutine);
        }
        multiplierCoroutine = StartCoroutine(MultiplierRoutine(multiplier, duration));
    }

    private IEnumerator MultiplierRoutine(float multiplier, float duration)
    {
        SetMultiplier(multiplier);
        yield return new WaitForSeconds(duration);
        ResetMultiplier();
        multiplierCoroutine = null;
    }

    public void ResetSession()
    {
        if (multiplierCoroutine != null)
        {
            StopCoroutine(multiplierCoroutine);
            multiplierCoroutine = null;
        }
        sessionScoreBreakdown = new ScoreBreakdown();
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

    public void OnGameOver()
    {
        int finalScore = Mathf.FloorToInt(ScoreManager.instance.GetScore());
        var hs = Object.FindAnyObjectByType<HighScoreManager>();

        if (hs.IsHighScore(finalScore))
            hs.AddScore("Player", finalScore);
    }
}