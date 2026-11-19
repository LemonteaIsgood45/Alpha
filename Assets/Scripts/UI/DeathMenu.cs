using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenu : MonoBehaviour
{
    [SerializeField] private Health playerHealthData;
    [SerializeField] private GameObject deathMenuPanel;
    [SerializeField] private GameObject scoreSummary;

    private void OnEnable()
    {
        playerHealthData.OnHealthChange += DeadScreenActive;
    }

    private void OnDisable()
    {
        playerHealthData.OnHealthChange -= DeadScreenActive;
    }


    private void Start()
    {
        if (deathMenuPanel != null)
        {
            deathMenuPanel.SetActive(false);
        }

        if (scoreSummary != null)
        {
            scoreSummary.SetActive(false);
        }
    }

    private void DeadScreenActive(int currentHealth, int maxHealth)
    {
        if (currentHealth <= 0)
        {
            deathMenuPanel.SetActive(true);
            scoreSummary.SetActive(true);
            //Remember that this have to have a counter scale Time.timeScale = 1f in GameManager or on the button oke? Refactor this when
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Debug.Log("3");
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        playerHealthData.ResetHealth();
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        Debug.Log("2");
        SceneManager.LoadScene("MainMenu");
    }
}
