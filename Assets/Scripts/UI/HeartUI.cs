using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class HeartUI : MonoBehaviour
{
    // Get these from player
    [SerializeField] Health playerHealthData;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;
    [SerializeField] private Image emptyImagePrefab;

    private List<Image> hearts;

    private void Awake()
    {
        hearts = new List<Image>();
    }

    private void OnEnable()
    {
        if (playerHealthData != null)
        {
            playerHealthData.OnHealthChange += UpdateHeartsUI;
            UpdateHeartsUI(playerHealthData.currentHealth, playerHealthData.maxHealth);
        }

        for (int i = 0; i < playerHealthData.maxHealth; i++)
        {
            Image heart = Instantiate(emptyImagePrefab, transform);
            heart.sprite = fullHeartSprite;
            hearts.Add(heart);
        }
    }

    private void OnDisable()
    {
        if (playerHealthData != null)
        {
            playerHealthData.OnHealthChange -= UpdateHeartsUI;
        }
    }

    void UpdateHeartsUI(int currentHealth, int maxHealth)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeartSprite;
            }
            else
            {
                hearts[i].sprite = emptyHeartSprite;
            }
        }
    }
}