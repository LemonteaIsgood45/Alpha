using UnityEngine;
using TMPro;

public class PointCounter : MonoBehaviour
{
    [SerializeField] private Health playerHealthData;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text multiplierText;
    [SerializeField] private int digitCount = 7; 

    private bool isCounting = true;

    private float baseScoreIncreaseRate;

    private string formatString;

    private void OnEnable()
    {
        playerHealthData.OnHealthChange += HandleHealthChange;
        ScoreManager.instance.onMultiplierChange += HandleMultiplierChange;
    }

    private void OnDisable()
    {
        playerHealthData.OnHealthChange -= HandleHealthChange;
        ScoreManager.instance.onMultiplierChange -= HandleMultiplierChange;
    }

    private void Start()
    {
        formatString = "D" + digitCount;
        baseScoreIncreaseRate = ScoreManager.instance.baseScoreIncreaseRate;
        UpdateScoreDisplay();
    }

    private void Update()
    {
        OnStartCount();
    }

    public void OnStartCount()
    {
        if (!isCounting) return;

        ScoreManager.instance.AddScore(baseScoreIncreaseRate * Time.deltaTime, ScoreSource.PassiveDistance);
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText == null) return;

        int scoreInt = Mathf.FloorToInt(ScoreManager.instance.GetScore());

        scoreText.text = scoreInt.ToString(formatString);
    }

    private void HandleHealthChange(int currentHealth, int maxHealth)
    {
        if (currentHealth == 0)
        {
            StopCounting();
        }
    }

    public void StopCounting()
    {
        isCounting = false;
    }

    public void SetCounting(bool active)
    {
        isCounting = active;
    }

    private void HandleMultiplierChange(float multiplier)
    {
        multiplierText.text = 'x' + multiplier.ToString();
    }
}