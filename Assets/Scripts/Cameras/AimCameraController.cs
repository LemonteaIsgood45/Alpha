using Unity.Cinemachine;
using UnityEngine;

public class AimCameraController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private CinemachineCamera _camera;
    [SerializeField] private BoolEventChannelSO _aimCameraChannel;
    [SerializeField] private Transform _cameraOffSet;

    private void Awake()
    {
        CinemachineFollow follow = _camera.GetComponent<CinemachineFollow>();
        follow.FollowOffset = _cameraOffSet.localPosition;
    }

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
            Cursor.lockState = GameManager.instance.isHandGestureMode
                ? CursorLockMode.Confined
                : CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            _camera.Priority = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
