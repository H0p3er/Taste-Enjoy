using UnityEngine;

public class PickupState : State<Character>
{
    Animator _animator;
    InteractAnimation _stateMachine;

    public PickupState(Character owner, InteractAnimation stateMachine, Animator animator) : base(owner)
    {
        _animator = animator;
        _stateMachine = stateMachine;
    }

    public override void Enter()
    {
        _animator.Play("Pickup", (int)_owner.interactSystem.BodyLayer);
    }

    public override void Update()
    {        
        if (AnimationFinish()) _stateMachine.ChangeState(InteractAction.HoldingObject);
    }

    public override void Exit() { 
        base.Exit();   
    }  

    private bool AnimationFinish()
    {
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo((int)_owner.interactSystem.BodyLayer);

        return stateInfo.IsName("Pickup") && stateInfo.normalizedTime >= 1f;
    }
}
