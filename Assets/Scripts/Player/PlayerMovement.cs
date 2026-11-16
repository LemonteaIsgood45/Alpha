using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float turnSpeed = 30f;
    [SerializeField] private float moveSpeed = 20f;

    [Header("Rotation")]
    [SerializeField] private float maxPitch = 30f;
    [SerializeField] private float maxYaw = 15f;
    [SerializeField] private float maxRoll = 30f;

    [Header("Camera")]
    [SerializeField] private Transform _cameraFollowObject;
    [SerializeField] private float _distance = 10f;

    private float pitch;
    private float roll;
    private float yaw;

    [Header("Player Movement")]
    [SerializeField] private float _moveSmoothTime = 0.15f;
    private Vector3 _movementSmoothing;

    protected Rigidbody rb;
    private PlayerInput playerInput;
    private Vector2 moveValue;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        playerInput.actions.FindActionMap("Player")?.Enable();
    }

    private void OnDisable()
    {
        playerInput.actions.FindActionMap("Player")?.Disable();
    }

    public void OnMove(InputValue value)
    {
        moveValue = value.Get<Vector2>();
    }

    private void Update()
    {
        //HandleCameraFollowObject();
    }

    private void FixedUpdate()
    {
        Rotation();
        Move();
        HandleCameraFollowObject();
    }

    void Rotation()
    {
        float horizontal = moveValue.x;
        float vertical = moveValue.y;

        if (Mathf.Abs(horizontal) > 0.01f)
        {
            roll = Mathf.Lerp(roll, -horizontal * maxRoll, Time.fixedDeltaTime * turnSpeed);
            yaw = Mathf.Lerp(yaw, horizontal * maxYaw, Time.fixedDeltaTime * turnSpeed);
        }
        else
        {
            roll = Mathf.Lerp(roll, 0f, Time.fixedDeltaTime * turnSpeed);
            yaw = Mathf.Lerp(yaw, 0f, Time.fixedDeltaTime * turnSpeed);
        }

        if (Mathf.Abs(vertical) > 0.01f)
        {
            pitch = Mathf.Lerp(pitch, -vertical * maxPitch, Time.fixedDeltaTime * turnSpeed);
        }
        else
        {
            pitch = Mathf.Lerp(pitch, 0f, Time.fixedDeltaTime * turnSpeed);
        }

        rb.MoveRotation(Quaternion.Euler(pitch, yaw, roll));
    }

    void Move()
    {
        Vector3 targetVelocity;
        if (GameManager.instance.isHandGestureMode)
        {
            var g = GestureReceiver.Instance;
            targetVelocity = new Vector3(g.MoveX * moveSpeed, g.MoveY * moveSpeed, 0f);
            Debug.Log($"{g.MoveX} {g.MoveY} {g.Shooting}");
        }
        else
        {
            targetVelocity = new Vector3(moveValue.x * moveSpeed, moveValue.y * moveSpeed, 0f);
        }

        rb.linearVelocity = Vector3.SmoothDamp(
            rb.linearVelocity,
            targetVelocity,
            ref _movementSmoothing,
            _moveSmoothTime
        );
    }

    private void HandleCameraFollowObject()
    {
        _cameraFollowObject.position = transform.position + transform.forward * _distance;
    }
}
