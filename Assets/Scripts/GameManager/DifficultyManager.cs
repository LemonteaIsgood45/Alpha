using UnityEngine;
using System;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }

    [Header("Difficulty Settings")]
    [SerializeField] private float _minDifficultyScore = 0f;
    [Tooltip("Score at which difficulty reaches its maximum cap.")]
    [SerializeField] private float _maxDifficultyScore = 10000f;

    [SerializeField] private float _minDifficultyMultiplier = 0.5f;
    [SerializeField] private float _maxDifficultyMultiplier = 1.5f;

    [Header("Difficulty Curve")]
    [SerializeField] private AnimationCurve _difficultyCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    public event Action<float> OnDifficultyChanged;

    private float _currentDifficultyFactor = 0.5f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (ScoreManager.instance == null) return;

        float currentScore = ScoreManager.instance.GetScore();

        float progress = Mathf.InverseLerp(_minDifficultyScore, _maxDifficultyScore, currentScore);

        float evaluatedProgress = _difficultyCurve.Evaluate(progress);

        float newDifficulty = Mathf.Lerp(_minDifficultyMultiplier, _maxDifficultyMultiplier, evaluatedProgress);

        if (!Mathf.Approximately(_currentDifficultyFactor, newDifficulty))
        {
            _currentDifficultyFactor = newDifficulty;
            OnDifficultyChanged?.Invoke(_currentDifficultyFactor);
        }
    }

    public float GetDifficultyFactor()
    {
        return _currentDifficultyFactor;
    }
}