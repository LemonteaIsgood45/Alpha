using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class AimWeapon : MonoBehaviour, IWeapon
{
    [Header("Weapon")]
    [SerializeField] private BoolEventChannelSO _activeEventChannel;
    [SerializeField] private GameObjectEventChannelSO _gameObjectEventChannel;
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _followObject;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private ObjectPool _projectilePool;

    [Header("Rotation Settings")]
    [SerializeField] private float _maxAngle = 60;
    [SerializeField] private float _maxRange = 20f;
    [SerializeField] private float _mouseSensitivity = 0.1f;
    [SerializeField] private float _maxRaycastDistance = 200f;

    public LayerMask RaycastLayerMask;
    private float _pitch = 0f;
    private float _yaw = 0f;
    private bool _isActive = false;
    private Vector2 _lookValue;

    private void OnEnable()
    {
        _activeEventChannel.OnEventRaised += OnActive;
        _gameObjectEventChannel.OnEventRaised += HanddleRecycleProjectile;
    }

    private void OnDisable()
    {
        _activeEventChannel.OnEventRaised -= OnActive;
        _gameObjectEventChannel.OnEventRaised -= HanddleRecycleProjectile;
    }

    private void OnLook(InputValue value)
    {
        _lookValue = value.Get<Vector2>();
    }

    private void OnCancelActive(InputValue value)
    {
        Debug.Log("OnCancelActive: Right mouse was clicked");
        _isActive = false;
        _activeEventChannel.RaiseEvent(false);
    }

    private void OnAttack(InputValue value)
    {
        if (_isActive)
        {
            HandleShooting();
        }
    }

    private void Update()
    {
        if (_isActive)
        {
            HandleWeaponRotation();
            HandleAimingRay();
        } 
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
        Debug.Log($"This {name} weapon is activated");
        _isActive = true;
        ResetRotation();
    }

    public virtual void DeActive()
    {
        Debug.Log($"This {name} weapon is deactivated");
        _isActive = false;
    }

    public void OnActive(bool value)
    {
        if (value)
        {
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

        transform.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }

    private void HandleFollowObject()
    {
        _followObject.position = transform.position + (transform.forward * _maxRange);
    }

    private void HandleAimingRay()
    {
        // change the origin with a Transform of the muzzle 
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, _maxRaycastDistance, RaycastLayerMask))
        {
            // hitPosition is for displaying or in the future add an interface like HighLightable then get the script to active the object own displaying hit function
            Vector3 hitPosition = transform.position + (transform.forward * hit.distance);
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
        // Maybe do the shooting here to pass parameters into the projectile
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
