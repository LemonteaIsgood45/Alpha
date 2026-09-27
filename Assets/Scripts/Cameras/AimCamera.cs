using System;
using Unity.Cinemachine;
using UnityEngine;

public class AimCamera : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _camera;
    [SerializeField] private BoolEventChannelSO _aimCameraChannel;

    private void OnEnable()
    {
        _aimCameraChannel.OnEventRaised += OnAbilityActive;
    }

    private void OnDisable()
    {
        _aimCameraChannel.OnEventRaised -= OnAbilityActive;
    }

    private void OnAbilityActive(bool value)
    {
        if (value)
        {
            _camera.Priority = 11;
        }
        else
        {
            _camera.Priority = 0;
        }
    }
}
