
using Cinemachine;
using UnityEngine;

public class CharacterWalking : State<Character>
{
    MovementAnimation _stateMachine;
    Animator _animator;
    InputReader _inputReader;


    public CharacterWalking(Character owner, MovementAnimation stateMachine, Animator animator) : base(owner)
    {
        _owner = owner;
        _animator = animator;
        _inputReader = owner.inputReader;
        _stateMachine = stateMachine;
    }

    public override void Enter()
    {
        _animator.SetBool("isWalking", true);
    }

    public override void Update()
    {
        if (_inputReader.MoveDirection.sqrMagnitude <= 0f) _stateMachine.ChangeState(CharacterMoveState.Standing);
    }

    public override void Exit()
    {
        _animator.SetBool("isWalking", false);
    }
}
