using System;
using System.Collections;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [SerializeField] public float baseScoreIncreaseRate = 100f;
    // maybe overflow, planning to do crazy stuff
    private float score = 0;
    private float multiplier = 1f;

    public event Action<float> onMultiplierChange;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance);
            return;
        }
        instance = this;
    }

    public float GetScore()
    {
        return score;
    }

    public float GetMultiplier()
    {
        return multiplier;
    }

    public void AddScore(float point)
    {
        score += (point * multiplier);
    }

    public void DeductScore(float point)
    {
        score -= point;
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
}
