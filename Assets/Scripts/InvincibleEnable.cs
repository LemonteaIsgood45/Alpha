using System;
using UnityEngine;
using TMPro;
using System.Collections;

public class InvincibleEnable : MonoBehaviour
{
    [SerializeField] private TMP_Text invincibleCountdown;
    [SerializeField] private Damageable damageable;

    [SerializeField] float invincibleDuration = 3;
    [SerializeField] float flashInterval = 0.25f;

    private void OnEnable()
    {
        if (!damageable.isInvulnerable)
        {
            StartCoroutine(Invincible());
        }
    }

    public void OnInvincible()
    {
        StartCoroutine(Invincible());
    }

    private IEnumerator Invincible()
    {
        damageable.isInvulnerable = true;
        invincibleCountdown.gameObject.SetActive(true);
        float timer = 0;
        float interval = 0;
        //bool visible = false;

        Debug.Log("Enter invincible");

        while (timer < invincibleDuration)
        {
            float remainingTime = invincibleDuration - timer;

            if (invincibleCountdown != null)
            {
                invincibleCountdown.text = remainingTime.ToString("F1") + "s";
            }

            if (interval > flashInterval)
            {
                //Player model visible false
                interval -= flashInterval;
            }

            interval += Time.deltaTime;
            timer += Time.deltaTime;
            yield return null;
        }

        damageable.isInvulnerable = false;
        invincibleCountdown.gameObject.SetActive(false);
        Debug.Log("Exit invincible");
    }
}
