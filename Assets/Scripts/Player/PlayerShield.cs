using System.Collections;
using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    [SerializeField] private GameObject _shieldPrefab;
    [SerializeField] private FloatEventChannelSO _onShieldActivation;

    private float _currentDuration;

    private void OnEnable()
    {
        if (_onShieldActivation != null)
        {
            _onShieldActivation.OnEventRaised += OnShieldActivation;
        }
    }

    private void OnDisable()
    {
        if (_onShieldActivation != null)
        {
            _onShieldActivation.OnEventRaised -= OnShieldActivation;
        }
    }

    private void Update()
    {
        
    }

    private void OnShieldActivation(float value)
    {
        _currentDuration = value;
    }
}
