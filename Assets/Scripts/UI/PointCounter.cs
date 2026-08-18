using UnityEngine;
using TMPro;

public class PointCounter : MonoBehaviour
{
    [SerializeField] private Health playerHealthData;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private float pointsPerSecond = 100f;
    [SerializeField] private int digitCount = 7; 

    private float currentScore;
    private bool isCounting = true;

    private void OnEnable()
    {
        playerHealthData.OnHealthChange += HandleHealthChange;
    }

    private void OnDisable()
    {
        playerHealthData.OnHealthChange -= HandleHealthChange;
    }

    private void Start()
    {
        UpdateScoreDisplay();
    }

    private void Update()
    {
        if (!isCounting) return;

        currentScore += pointsPerSecond * Time.deltaTime;

        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText == null) return;

        int scoreInt = Mathf.FloorToInt(currentScore);

        scoreText.text = scoreInt.ToString("D" + digitCount);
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

    public void AddPoints(float amount)
    {
        currentScore += amount;
        UpdateScoreDisplay();
    }

    public void SetCounting(bool active)
    {
        isCounting = active;
    }

    public void ResetScore()
    {
        currentScore = 0f;
        UpdateScoreDisplay();
    }
}