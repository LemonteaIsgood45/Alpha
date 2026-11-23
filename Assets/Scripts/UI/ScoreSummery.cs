using UnityEngine;
using TMPro;

public class ScoreSummery : MonoBehaviour
{
    [SerializeField] private TMP_Text totalScore;
    [SerializeField] private TMP_Text baseScore;
    [SerializeField] private TMP_Text coinScore;
    [SerializeField] private TMP_Text _enemyKilledScore;
    [SerializeField] private TMP_Text _bonusScore;
    [SerializeField] private int digitCount = 7;

    private string formatString = "D";

    private void Awake()
    {
        formatString += digitCount;
    }

    private void OnEnable()
    {
        var breakdown = ScoreManager.instance.GetScoreBreakdown();
        ScoreManager.instance.OnGameOver();
        ScoreManager.instance.ResetSession();
        if (totalScore != null)
        {
            totalScore.text = ((int)breakdown.finalScore).ToString(formatString);
        }
        if (baseScore != null)
        {
            baseScore.text = ((int)breakdown.passiveScore).ToString(formatString);
        }

        if (coinScore != null)
        {
            coinScore.text = ((int)breakdown.coinScore).ToString(formatString);
        }

        if (_enemyKilledScore != null)
        {
            _enemyKilledScore.text = ((int)breakdown.enemyScore).ToString(formatString);
        }

        if (_bonusScore != null)
        {
            _enemyKilledScore.text = ((int)breakdown.bonusScore).ToString(formatString);
        }
    }
}
