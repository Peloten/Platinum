using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputReader : MonoBehaviour
{
    private PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction runAction;

    public Vector2 MoveVector { get; private set; }
    public bool JumpPressedThisFrame { get; private set; }
    public bool RunPressed { get; private set; }

    [Header("Action Names")]
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string jumpActionName = "Jump";
    [SerializeField] private string runActionName = "run";

    private void Awake()
    {
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        ResolveActions();
    }
    private void Update()
    {
        MoveVector = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        JumpPressedThisFrame = jumpAction != null && jumpAction.WasPerformedThisFrame();
        RunPressed = runAction != null && runAction.IsPressed();

    }

    private void ResolveActions()
    {
        if (playerInput == null || playerInput.actions == null)
        {
            Debug.Log("[PlayerInput Action Asset] 확인 필요");
            return;
        }

        moveAction = FindAction(moveActionName);
        jumpAction = FindAction(jumpActionName);
        runAction = FindAction(runActionName);
    }

    private InputAction FindAction(string actionName)
    {
        if (string.IsNullOrWhiteSpace(actionName))
        {
            return null;
        }

        InputAction action = playerInput.actions.FindAction(actionName, false);
        if (action == null)
        {
            Debug.LogWarning($"[PlayerInputReader] Action 못 찾음 : {actionName} ");
        }
        return action;
    }
}
