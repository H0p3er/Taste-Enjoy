using UnityEngine;

public class IdleState : State<Character>
{
    Animator _animator;
    InteractAnimation _stateMachine;
    InputReader _inputReader;

    public IdleState(Character owner, InteractAnimation stateMachine, Animator animator) : base(owner)
    {
        _owner = owner;
        _animator = animator;
        _stateMachine = stateMachine;
    }

    public override void Enter()
    {
        _animator.Play("Idle", (int)_owner.interactSystem.BodyLayer);
    }

    public override void Update()
    {
      /*  _stateMachine.ChangeState(CharacterInteractState.PickUp);*/

    }

    public override void Exit()
    {
        
    }
}
