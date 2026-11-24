using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class AimWeapon : MonoBehaviour, IWeapon
{
    [Header("Event Channels")]
    [SerializeField] private BoolEventChannelSO _activeEventChannel;
    [SerializeField] private GameObjectEventChannelSO _gameObjectEventChannel;
    [SerializeField] private VoidEventChannelSO _onPlayerDeath;
    [Header("Weapon")]
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _followObject;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private ObjectPool _projectilePool;
    [SerializeField] private GameObject _indicatorPrefab;
    [SerializeField] private float _coolDown = 4;
    [SerializeField] private float _onAimingTimeScale = 0.1f;

    [Header("Audio")]
    [SerializeField] private AudioClip _fireWeapon;
    [SerializeField, Range(0.0001f, 1)] private float _fireVolume;

    [Header("Rotation Settings")]
    [SerializeField] private float _maxAngle = 60;
    [SerializeField] private float _maxRange = 20f;
    [SerializeField] private float _mouseSensitivity = 0.1f;
    [SerializeField] private float _maxRaycastDistance = 1000f;
    [SerializeField] private float _gestureSmoothing = 15f;

    [Header("Hand Gesture Tuning")]
    [SerializeField] private float _jitterDeadzone = 0.4f;
    [SerializeField] private float _slowSmoothing = 4f; 
    [SerializeField] private float _fastSmoothing = 25f; 
    [SerializeField] private float _fastDistance = 10f;

    [SerializeField] private Health playerHealthData;
    public LayerMask RaycastLayerMask;
    private float _pitch = 0f;
    private float _yaw = 0f;
    private bool _isActive = false;
    private Vector2 _lookValue;
    private Quaternion _rotation = new Quaternion();
    private float _currentCoolDown;
    private bool _isPlayerDead; 

    private void OnEnable()
    {
        _activeEventChannel.OnEventRaised += OnActive;
        _gameObjectEventChannel.OnEventRaised += HanddleRecycleProjectile;
        _onPlayerDeath.OnEventRaised += OnDeath;
    }

    private void OnDisable()
    {
        _activeEventChannel.OnEventRaised -= OnActive;
        _gameObjectEventChannel.OnEventRaised -= HanddleRecycleProjectile;
        _onPlayerDeath.OnEventRaised -= OnDeath;
    }

    private void OnLook(InputValue value)
    {
        _lookValue = value.Get<Vector2>();
    }

    private void OnCancelActive(InputValue value)
    {
        _isActive = false;
        _activeEventChannel.RaiseEvent(false);
    }

    private void OnAttack(InputValue value)
    {
        if (_isActive && _currentCoolDown <= 0 && !GameManager.instance.IsSettingUIOn)
        {
            HandleShooting();
            _currentCoolDown = _coolDown;
        }
    }

    private void OnActivateGun(InputValue value)
    {
        if (!_isActive && !GameManager.instance.IsSettingUIOn)
        {
            _activeEventChannel.RaiseEvent(true);
        }
    }

    private void Update()
    {
        UpdateCursorState();

        if (_isActive)
        {
            if (GameManager.instance.isHandGestureMode) HandleWeaponRotationHandGesture();
            else HandleWeaponRotation();
            HandleAimingRay();
            //Time.timeScale = _onAimingTimeScale;
        }
        else
        {
            _followObject.position = transform.position + (transform.forward * _maxRange);
            //Time.timeScale = 1f;
        }

        if (_currentCoolDown > 0) _currentCoolDown -= Time.deltaTime;

        _lookValue = Vector2.zero;
    }

    private void LateUpdate()
    {
        if (_isActive)
        {
            HandleFollowObject();
        }
    }

    public virtual void Active()
    {
        _isActive = true;
        Time.timeScale = _onAimingTimeScale;
        ResetRotation();
        UpdateCursorState();
    }

    public virtual void DeActive()
    {
        _isActive = false;
        if (!GameManager.instance.IsSettingUIOn && !_isPlayerDead && playerHealthData.currentHealth > 0)
        {
            Time.timeScale = 1f;
        }
        ResetRotation();
        UpdateCursorState();
    }

    public void UpdateCursorState()
    {
        bool shouldHideCursor = _isActive && !GameManager.instance.IsSettingUIOn;

        Cursor.lockState = shouldHideCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !_isActive && !shouldHideCursor;
    }

    public void OnActive(bool value)
    {
        if (value)
        {
            if (_isActive) return;
            Active();
        }
        else
        {
            DeActive();
        }
    }

    public virtual void HandleWeaponRotation()
    {
        _yaw += _lookValue.x * _mouseSensitivity;
        _pitch -= _lookValue.y * _mouseSensitivity;

        _yaw = Mathf.Clamp(_yaw, -_maxAngle, _maxAngle);
        _pitch = Mathf.Clamp(_pitch, -_maxAngle, _maxAngle);

        _rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }
    public virtual void HandleWeaponRotationHandGesture()
    {
        var g = GestureReceiver.Instance;
        if (g == null) return;

        float targetYaw = g.AimX * _maxAngle;
        float targetPitch = g.AimY * _maxAngle;

        float dYaw = targetYaw - _yaw;
        float dPitch = targetPitch - _pitch;
        float dist = Mathf.Sqrt(dYaw * dYaw + dPitch * dPitch);

        if (dist > _jitterDeadzone)
        {
            float speed = Mathf.Lerp(_slowSmoothing, _fastSmoothing, Mathf.Clamp01(dist / _fastDistance));
            float t = 1f - Mathf.Exp(-speed * Time.deltaTime);
            _yaw = Mathf.Lerp(_yaw, targetYaw, t);
            _pitch = Mathf.Lerp(_pitch, targetPitch, t);
        }
        _rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }

    private void HandleFollowObject()
    {
        _followObject.position = transform.position + (_rotation * Vector3.forward * _maxRange);
    }

    private void HandleAimingRay()
    {
        if (Physics.Raycast(_muzzle.position, _rotation * Vector3.forward, out RaycastHit hit, _maxRaycastDistance, RaycastLayerMask))
        {
            // hitPosition is for displaying or in the future add an interface like HighLightable then get the script to active the object own displaying hit function
            Vector3 hitPosition = hit.point;

            _followObject.position = hitPosition;

            if (_indicatorPrefab != null)
            {
                _indicatorPrefab.transform.position = hitPosition;
                _indicatorPrefab.gameObject.SetActive(true);
            }
        }
        else
        {
            if (_indicatorPrefab != null)
            {
                _indicatorPrefab.gameObject.SetActive(false);
            }
        }
    }

    private void HandleShooting()
    {
        GameObject projectile = _projectilePool.GetObject();
        if (projectile == null)
        {
            Debug.Log($"GameObject: {this}, Can't get projectile from object pool.");
            return;
        }

        projectile.gameObject.transform.position = _muzzle.position;
        projectile.gameObject.transform.rotation = Quaternion.LookRotation((_followObject.position - _muzzle.position).normalized);

        projectile.SetActive(true);
        AudioManager.instance.PlaySoundFXClip(_fireWeapon, this.transform, _fireVolume);
        // Maybe do the shooting here to pass parameters into the projectile
    }

    private void OnDeath()
    {
        _isPlayerDead = true;
    }

    private void HanddleRecycleProjectile(GameObject gameObject)
    {
        _projectilePool.ReturnObject(gameObject);
    }

    private void ResetRotation()
    {
        _pitch = 0f;
        _yaw = 0f;
        transform.localRotation = Quaternion.identity;
        _followObject.position = transform.position + (transform.forward * _maxRange);
    }
}
