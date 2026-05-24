using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float runSpeed = 8.0f;
    public float jumpForce = 7.0f;
    public LayerMask groundLayer;

    [Header("Ref")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private PlayerInputReader playerInputReader;
    [SerializeField] private PlayerAnimController playerAnimController;
    [SerializeField] private bool isGrounded;
    [SerializeField] private bool isJumped;
    [SerializeField] private float rotateSpeed = 10.0f;

    Vector2 inputDirection;
    int jumpCount = 0;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (playerInputReader == null) playerInputReader = GetComponent<PlayerInputReader>();
    }

    private void Update()
    {
        inputDirection = playerInputReader != null ? playerInputReader.MoveVector : Vector2.zero;

        if (playerInputReader.JumpPressedThisFrame)
        {
            isJumped = true;
        }

        UpdateMoveAnimation();
    }

    private void FixedUpdate()
    {
        PlayMove();
        PlayJump();
        RotateToMoveDirection();
    }

    private Vector3 GetCameraMoveDirection()
    {
        Transform cam = Camera.main.transform;

        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 MoveDir = camForward * inputDirection.y + camRight * inputDirection.x;

        return MoveDir;
    }

    private void PlayMove()
    {
        Vector3 moveDir = GetCameraMoveDirection();
        Vector3 velocity = rb.linearVelocity;

        float currentSpeed = playerInputReader.RunPressed ? runSpeed : moveSpeed;

        velocity.x = moveDir.x * currentSpeed;
        velocity.z = moveDir.z * currentSpeed;

        rb.linearVelocity = velocity;
    }

    private void PlayJump()
    {
        if (!isJumped)
        {
            return;
        }

        isJumped = false;
        jumpCount++;

        if (jumpCount > 2 && isGrounded == false)
        {
            return;
        }

        playerAnimController.PlayJumpTrigger();

        Vector3 velocity = rb.linearVelocity;
        velocity.y = jumpForce;
        rb.linearVelocity = velocity;

        isGrounded = false;
        playerAnimController.SetIsGrounded(false);
    }

    public void GroundActivate()
    {
        isGrounded = true;
        jumpCount = 0;
        playerAnimController.SetIsGrounded(true);
    }

    public void GroundDeactivate()
    {
        isGrounded = false;
        jumpCount = 0;
        playerAnimController.SetIsGrounded(false);
    }

    private void RotateToMoveDirection()
    {
        Vector3 moveDir = GetCameraMoveDirection();

        if(moveDir.sqrMagnitude < 0.01f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(moveDir);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    private void UpdateMoveAnimation()
    {
        float inputMagnitude = inputDirection.magnitude;

        if(inputMagnitude < 0.01)
        {
            playerAnimController.SetSpeed(0f);
            return;
        }

        if (playerInputReader.RunPressed)
        {
            playerAnimController.SetSpeed(1f);
        }
        else
        {
            playerAnimController.SetSpeed(0.5f);
        }
    }
}
