using UnityEngine;

public class CharacterStanding : State<Character>
{
    Animator _animator;
    InputReader _inputReader;
    MovementAnimation _stateMachine;

    public CharacterStanding(Character owner, MovementAnimation stateMachine, Animator animator) : base(owner)
    {
        _owner = owner;
        _animator = animator;
        _inputReader = owner.inputReader;
        _stateMachine = stateMachine;
    }

    public override void Enter()
    {
        _animator.Play("Standing", (int) _owner.movementSystem.BodyLayer);
    }

    public override void Update()
    {

        if (_inputReader.MoveDirection.sqrMagnitude > 0f) _stateMachine.ChangeState(CharacterMoveState.Waking);

        /*        if (_inputReader.MoveDirection.sqrMagnitude > 0) {
            _playerStateMachine.ChangeState(new CharacterWalking(_player));
        } 
        else if (_inputReader.LookDirection.x > 0)
        {
            _playerStateMachine.ChangeState(new CharacterTurnRight(_player));
        }
        else if (_inputReader.LookDirection.x < 0)
        {
            _playerStateMachine.ChangeState(new CharacterTurnLeft(_player));
        }*/
    }

    public override void Exit()
    {
      
    }
}