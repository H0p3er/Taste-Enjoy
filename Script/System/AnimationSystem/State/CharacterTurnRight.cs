using UnityEngine;

/*public class CharacterTurnRight : State<ICharacterMovement>
{

    StateMachine<ICharacterMovement> _playerStateMachine;
    Animator _animator;
    InputReader _inputReader;

    public CharacterTurnRight(PlayerMovementSystem owner) : base(owner)
    {
        _animator = owner.player.animator;
        _inputReader = owner.player.inputReader;
        _playerStateMachine = owner.stateMachine;
    }

    public override void Enter()
    {
        _animator.Play("TurnRight");
    }

    public override void Update()
    {
*//*        if (_inputReader.MoveDirection.sqrMagnitude > 0)
        {
            _playerStateMachine.ChangeState(new CharacterWalking(_owner));
        }
        else if (_inputReader.LookDirection.x == 0)
        {
            _playerStateMachine.ChangeState(new CharacterIdle(_owner));
        }
        else if (_inputReader.LookDirection.x > 0)
        {
            _playerStateMachine.ChangeState(new CharacterTurnLeft(_owner));
        }*//*
    }

    public override void Exit()
    {

    }
}*/