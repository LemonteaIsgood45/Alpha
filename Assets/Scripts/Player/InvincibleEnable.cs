using System;
using UnityEngine;
using TMPro;
using System.Collections;

public class InvincibleEnable : MonoBehaviour
{
    [Header("Event channels")]
    [SerializeField] private VoidEventChannelSO _onPlayerTakeDamage;
    [SerializeField] private FloatEventChannelSO _onShieldActivation;

    [Header("References")]
    [SerializeField] private GameObject _shieldObject;
    [SerializeField] private TMP_Text _invincibleCountdown;
    [SerializeField] private Damageable _damageable;

    [Header("Parameters")]
    [SerializeField] private float _invincibleDuration = 3;

    [Header("Expiry flicker")]
    [SerializeField] private float _warningTime = 2f;
    [SerializeField] private float _slowFlashInterval = 0.3f;
    [SerializeField] private float _fastFlashInterval = 0.03f;

    private float _currentDuration;
    private Coroutine _onInvincible;

    private void Start()
    {
        _currentDuration = _invincibleDuration;

        if (_shieldObject != null)
        {
            _shieldObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (!_damageable.isInvulnerable)
        {
            StartInvincible(_invincibleDuration);
        }

        if (_onPlayerTakeDamage != null)
        {
            _onPlayerTakeDamage.OnEventRaised += OnInvincible;
        }

        if (_onShieldActivation != null)
        {
            _onShieldActivation.OnEventRaised += OnShieldActivation;
        }
    }

    private void OnDisable()
    {
        StopInvincible();

        if (_onPlayerTakeDamage != null)
        {
            _onPlayerTakeDamage.OnEventRaised -= OnInvincible;
        }

        if (_onShieldActivation != null)
        {
            _onShieldActivation.OnEventRaised -= OnShieldActivation;
        }
    }

    public void OnInvincible()
    {
        StartInvincible(_invincibleDuration);
    }

    private void OnShieldActivation(float value)
    {
        StartInvincible(value);
    }

    private void StartInvincible(float duration)
    {
        if (_onInvincible != null)
        {
            StopCoroutine(_onInvincible);
            _onInvincible = null;
        }
        _onInvincible = StartCoroutine(Invincible(duration));
    }

    private void StopInvincible()
    {
        if (_onInvincible != null)
        {
            StopCoroutine(_onInvincible);
            _onInvincible = null;
        }

        if (_shieldObject != null)
        {
            _shieldObject.SetActive(false);
        }
    }

    private IEnumerator Invincible(float duration)
    {
        _damageable.isInvulnerable = true;

        if (_invincibleCountdown != null)
            _invincibleCountdown.gameObject.SetActive(true);

        if (_shieldObject != null)
            _shieldObject.SetActive(true);

        float timer = 0f;
        float flickerTimer = 0f;
        bool shieldVisible = true;

        Debug.Log("Enter invincible");

        while (timer < duration)
        {
            float remainingTime = duration - timer;

            if (_invincibleCountdown != null)
                _invincibleCountdown.text = remainingTime.ToString("F1") + "s";

            float warn = Mathf.Min(_warningTime, duration);

            if (remainingTime <= warn)
            {
                float t = 1f - (remainingTime / warn);
                float interval = Mathf.Lerp(_slowFlashInterval, _fastFlashInterval, t * t);

                flickerTimer += Time.deltaTime;
                if (flickerTimer >= interval)
                {
                    flickerTimer = 0f;
                    shieldVisible = !shieldVisible;
                    if (_shieldObject != null)
                        _shieldObject.SetActive(shieldVisible);
                }
            }
            else
            {
                flickerTimer = 0f;
                shieldVisible = true;
                if (_shieldObject != null && !_shieldObject.activeSelf)
                    _shieldObject.SetActive(true);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        _damageable.isInvulnerable = false;

        if (_invincibleCountdown != null)
            _invincibleCountdown.gameObject.SetActive(false);

        if (_shieldObject != null)
            _shieldObject.SetActive(false);

        Debug.Log("Exit invincible");
    }
}