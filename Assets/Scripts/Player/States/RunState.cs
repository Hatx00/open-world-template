using UnityEngine;

namespace Game.Player.States { }
public sealed class RunState : PlayerState
{
    public RunState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        
    }

    public override void Update()
    {
        bool hasMoveInput = stateMachine.PlayerInput.MoveInput.sqrMagnitude > 0.01f;
        bool jumpPressed = stateMachine.PlayerInput.JumpPressed;
        bool isGrounded = stateMachine.GroundChecker.IsGrounded;

        if (jumpPressed && isGrounded)
        {
            stateMachine.ChangeState(new JumpState(stateMachine));
            return;
        }

        if (!hasMoveInput)
        {
            stateMachine.ChangeState(new IdleState(stateMachine));
            return;
        }

        stateMachine.Move.Tick();
    }

    public override void PhysicsUpdate()
    {
        stateMachine.Move.PhysicsTick(Time.fixedDeltaTime);
    }

    public override void Exit()
    {
        
    }
}