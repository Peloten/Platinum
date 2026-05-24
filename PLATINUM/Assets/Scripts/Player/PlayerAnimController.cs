using UnityEngine;

public class PlayerAnimController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [SerializeField] private string movementParameterName = "Base Layer.Movement";
    [SerializeField] private string speedParameterName = "Speed";
    [SerializeField] private string isJumpedParameterName = "IsJumped";
    [SerializeField] private string isGroundedParameterName = "IsGrounded";

    [SerializeField] private float inputDeadZone = 0.1f;

    public float CurrentMoveX { get; private set; }
    public bool IsMoving { get; private set; }

    private int movementHash;
    private int speedHash;
    private int isJumpedHash;
    private int isGroundedHash;

    private void Awake()
    {
        movementHash = Animator.StringToHash(movementParameterName);
        speedHash = Animator.StringToHash(speedParameterName);
        isJumpedHash = Animator.StringToHash(isJumpedParameterName);
        isGroundedHash = Animator.StringToHash(isGroundedParameterName);
    }

    public void PlayMovement()
    {
        if (animator == null) return;
        animator.Play(movementHash, 0, 0f);
    }

    public void PlayJumpTrigger()
    {
        if (animator == null) return;
        animator.SetTrigger(isJumpedHash);
    }

    public void SetIsGrounded(bool isGrounded)
    {
        if (animator == null) return;
        animator.SetBool(isGroundedHash, isGrounded);
    }

    public void SetSpeed(float speed)
    {
        animator.SetFloat(speedHash, speed);
    }
}
