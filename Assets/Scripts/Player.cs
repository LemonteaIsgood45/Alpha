using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float turnSpeed = 30f;
    [SerializeField] private float moveSpeed = 20f;

    // Rotation stuffs
    [SerializeField] private float maxPitch = 30f;
    [SerializeField] private float maxYaw = 15f;
    [SerializeField] private float maxRoll = 30f;
    private float pitch;
    private float roll;
    private float yaw;

    [SerializeField] float invincibleDuration = 3;
    [SerializeField] float flashInterval = 0.25f;

    private Rigidbody rb;
    private PlayerInput playerInput;
    private Vector2 moveValue;

    Damageable damageable;

    InvincibleEnable invincibleEnable;


    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        damageable = GetComponent<Damageable>();
        invincibleEnable = GetComponent<InvincibleEnable>();
    }

    private void OnEnable()
    {
        playerInput.actions.FindActionMap("Player")?.Enable();
    }

    private void OnDisable()
    {
        playerInput.actions.FindActionMap("Player")?.Disable();
    }


    void OnMove(InputValue value)
    {
        moveValue = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        Rotation();
        Move();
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
        //Chage linearVelocity to AddForce
        if (moveValue != Vector2.zero)
        {
            rb.linearVelocity = new Vector3(moveValue.x * moveSpeed, moveValue.y * moveSpeed, 0);
        } else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (damageable.isInvulnerable) return;
            Debug.Log("take Damage");
            if (damageable.isActiveAndEnabled)
            {
                damageable.Damage(1);
                invincibleEnable.OnInvincible();
            }
        }
    }
}
