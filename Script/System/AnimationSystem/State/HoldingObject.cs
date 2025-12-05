using UnityEngine;

public class HoldingObject : State<Character>
{
    Animator _animator;
    InteractAnimation _stateMachine;
    InputReader _inputReader;

    public HoldingObject(Character owner, InteractAnimation stateMachine, Animator animator) : base(owner)
    {
        _owner = owner;
        _animator = animator;
        _stateMachine = stateMachine;
    }

    public override void Enter()
    {
        _animator.Play("HoldBox", (int)_owner.interactSystem.BodyLayer);    
    }

    public override void Update()
    {
     
    }

    public override void Exit()
    {

    }
}
