using UnityEngine;

public class DropObject : State<Character>
{
    Animator _animator;
    InteractAnimation _stateMachine;
    InputReader _inputReader;

    public DropObject(Character owner, InteractAnimation stateMachine, Animator animator) : base(owner)
    {
        _owner = owner;
        _animator = animator;
        _stateMachine = stateMachine;
    }

    public override void Enter()
    {
        _animator.Play("Drop", (int)_owner.interactSystem.BodyLayer);
    }

    public override void Update()
    {

    }

    public override void Exit()
    {

    }
}
