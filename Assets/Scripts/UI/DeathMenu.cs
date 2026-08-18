using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenu : MonoBehaviour
{
    [SerializeField] private Health playerHealthData;
    [SerializeField] private GameObject deathMenuPanel;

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
    }

    private void DeadScreenActive(int currentHealth, int maxHealth)
    {
        if (currentHealth <= 0)
        {
            deathMenuPanel.SetActive(true);
            //Remember that this have to have a counter scale Time.timeScale = 1f in GameManager or on the button oke? Refactor this when
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        playerHealthData.ResetHealth();
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
