using UnityEngine;

/*public class CharacterTurnLeft : State<ICharacterMovement>
{
    StateMachine<ICharacterMovement> _stateMachine;
    Animator _animator;
    InputReader _inputReader;


    public CharacterTurnLeft(PlayerMovementSystem owner) : base(owner)
    {
        _owner = owner;
        _animator = owner.player.animator;
        _inputReader = owner.player.inputReader;
        _stateMachine = owner.stateMachine;
    }


    public override void Enter()
    {
        _animator.Play("TurnLeft");
    }

    public override void Update()
    {
        if (_owner is PlayerMovementSystem player)

        if (_inputReader.MoveDirection.sqrMagnitude > 0)
        {
            _stateMachine.ChangeState(new CharacterWalking(player));
        }
        else if (_inputReader.LookDirection.x == 0)
        {
            _stateMachine.ChangeState(new CharacterStanding(player));
        }   
        else if (_inputReader.LookDirection.x < 0)
        {
            _stateMachine.ChangeState(new CharacterTurnRight(player));
        }
    }

    public override void Exit()
    {
        
    }
}
*/