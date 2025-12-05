using UnityEngine;

public class PouringState : State<Character>
{
    Animator _animator;
    InteractAnimation _stateMachine;
    InputReader _inputReader;

    public PouringState(Character owner, InteractAnimation stateMachine) : base(owner)
    {
        _owner = owner;
    }

    public override void Enter()
    {
        _animator.SetBool("isInteracting", true);
        _animator.Play("Pouring", (int)_owner.interactSystem.BodyLayer);
    }

    public override void Update()
    {
        if (!_animator.GetBool("IsInteracting")) _stateMachine.ChangeState(InteractAction.HoldingObject);
    }

    public override void Exit()
    {
        _animator.SetBool("isInteracting", false);
    }
}
