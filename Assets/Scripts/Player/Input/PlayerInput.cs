using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player.Input { }
public sealed class PlayerInput : MonoBehaviour
{
    [SerializeField] private float pressThreshold = 0.01f;

    public Vector2 MoveInput { get; private set; }
    public bool SprintPressed { get; private set; }
    public bool JumpPressed { get; private set; }

    private InputActions _inputActions;

    private void Awake()
    {
        _inputActions = new InputActions();
    }

    private void OnEnable()
    {
        if (_inputActions == null) return;

        _inputActions.Player.Enable();

        _inputActions.Player.Move.performed += GetMove;
        _inputActions.Player.Move.canceled += GetMove;
        _inputActions.Player.Sprint.performed += GetSprint;
        _inputActions.Player.Sprint.canceled += GetSprint;
        _inputActions.Player.Jump.performed += GetJump;
        _inputActions.Player.Jump.canceled += GetJump;
    }

    private void OnDisable()
    {
        if (_inputActions == null) return;

        _inputActions.Player.Move.performed -= GetMove;
        _inputActions.Player.Move.canceled -= GetMove;
        _inputActions.Player.Sprint.performed -= GetSprint;
        _inputActions.Player.Sprint.canceled -= GetSprint;
        _inputActions.Player.Jump.performed -= GetJump;
        _inputActions.Player.Jump.canceled -= GetJump;

        ClearCache();

        _inputActions.Player.Disable();   
    }

    private void ClearCache()
    {
        MoveInput = Vector2.zero;
        SprintPressed = false;
        JumpPressed = false;
    }

    private void GetMove(InputAction.CallbackContext ctx)
    {
        MoveInput = ctx.ReadValue<Vector2>();
    }

    private void GetSprint(InputAction.CallbackContext ctx)
    {
        SprintPressed = ctx.ReadValue<float>() > pressThreshold;
    }

    private void GetJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
            JumpPressed = true;
    }
    public void ConsumeJump()
    {
        JumpPressed = false;
    }
}