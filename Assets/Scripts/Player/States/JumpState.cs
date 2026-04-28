using UnityEngine;

namespace Game.Player.States { }
public sealed class JumpState : PlayerState
{
    public JumpState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Jump.ExecuteJump();
        stateMachine.PlayerInput.ConsumeJump();
    }

    public override void Update()
    {
        bool hasMoveInput = stateMachine.PlayerInput.MoveInput.sqrMagnitude > 0.01f;
        bool isGrounded = stateMachine.GroundChecker.IsGrounded;

        // fell to the ground > decide next state
        if (isGrounded)
        {
            if (hasMoveInput)
                stateMachine.ChangeState(new RunState(stateMachine));
            else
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