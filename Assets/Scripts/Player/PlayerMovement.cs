using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Joystick _joystick;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private Animator _animator;

    [Header("Movement")]
    [SerializeField] private float _baseMoveSpeed = 6f;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _speedScalingPerLevel = 0.05f;

    public float _rotationSpeed;
    public float _acceleration;
    public float adjustWalk = 0.01f;
    public float adjustRun = 0.7f;

    [Header("Jump")]
    public float jumpForce = 7f;
    public float jumpCooldown = 3f;

    private bool canJump = true;

    public bool isEnabled = true;

    public float _currentSpeed = 0f;
    private Vector3 currentVelocity = Vector3.zero;

    // =========================================================
    // MOVEMENT SPEED
    // =========================================================

    public void ScaleSpeedByLevel(int level)
    {
        _moveSpeed =
            _baseMoveSpeed *
            (1f + (level * _speedScalingPerLevel));
    }


    // =========================================================
    // MOVEMENT
    // =========================================================

    private void MoveWithJoystick()
    {
        if (!isEnabled)
            return;

        Vector3 CameraRight =
            Camera.main.transform.right;

        Vector3 CameraForward =
            Camera.main.transform.forward;

        CameraRight.y = 0;
        CameraForward.y = 0;

        CameraRight.Normalize();
        CameraForward.Normalize();

        Vector3 moveDirection =
            (_joystick.Horizontal * CameraRight +
             _joystick.Vertical * CameraForward);


        if (moveDirection.sqrMagnitude > adjustWalk)
        {
            _animator.SetBool("isMoving", true);

            _currentSpeed = Mathf.MoveTowards(
                _currentSpeed,
                _moveSpeed * 2f,
                _acceleration * Time.fixedDeltaTime
            );

            _rigidbody.velocity = new Vector3(
                moveDirection.x * _currentSpeed,
                _rigidbody.velocity.y,
                moveDirection.z * _currentSpeed
            );

            Quaternion lookRotation =
                Quaternion.LookRotation(
                    moveDirection,
                    Vector3.up
                );

            transform.rotation = lookRotation;


            if (moveDirection.sqrMagnitude > adjustRun)
            {
                _animator.SetBool("isRunning", true);
            }
            else
            {
                _animator.SetBool("isRunning", false);
            }
        }
        else
        {
            _animator.SetBool("isMoving", false);
            _animator.SetBool("isRunning", false);

            _rigidbody.velocity = new Vector3(
                0,
                _rigidbody.velocity.y,
                0
            );
        }
    }


    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        // Desktop testing
        if (Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        MoveWithJoystick();
    }


    // =========================================================
    // JUMP
    // =========================================================

    public void Jump()
    {
        if (!isEnabled)
            return;

        if (!canJump)
            return;

        _animator.SetTrigger("Jump");

        StartCoroutine(JumpCooldown());
    }


    public void JumpActivate()
    {
        if (!isEnabled)
            return;

        _rigidbody.velocity = new Vector3(
            _rigidbody.velocity.x,
            0f,
            _rigidbody.velocity.z
        );

        _rigidbody.AddForce(
            Vector3.up * jumpForce,
            ForceMode.Impulse
        );
    }


    private IEnumerator JumpCooldown()
    {
        canJump = false;

        yield return new WaitForSeconds(
            jumpCooldown
        );

        canJump = true;
    }
}