using UnityEngine;

namespace Game.Player.Core { }
public sealed class PlayerStateMachine : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; }

    public PlayerInput PlayerInput { get; private set; }
    public Move Move { get; private set; }
    public Jump Jump { get; private set; }
    public GroundChecker GroundChecker { get; private set; }

    public void Initialize(PlayerInput playerInput, Move move, Jump jump, GroundChecker groundChecker)
    {
        PlayerInput = playerInput;
        Move = move;
        Jump = jump;
        GroundChecker = groundChecker;
    }

    private void Start()
    {
        ChangeState(new IdleState(this));
    }

    private void Update()
    {
        CurrentState?.Update();        
    }

    private void FixedUpdate()
    {
        CurrentState?.PhysicsUpdate();
    }

    public void ChangeState(PlayerState newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}