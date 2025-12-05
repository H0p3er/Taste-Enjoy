using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class InteractAnimation : StateMachine<Character>{
    [SerializeField] Animator _animator;

    Dictionary<InteractAction, State<Character>> _states = new ();

    private void Awake()
    {
        if (!TryGetComponent(out Animator animator)) return;

   
        if (!TryGetComponent<Character>(out Character character)) return;

        _animator = animator;

        _states.Add(InteractAction.Idle, new IdleState(character, this, _animator));
        _states.Add(InteractAction.Pickup, new PickupState(character, this, _animator));
        _states.Add(InteractAction.HoldingObject, new HoldingObject(character, this, _animator));
    }

    private void Start()
    {
        ChangeState(InteractAction.Idle);
    }

    public void ChangeState(InteractAction key) => base.ChangeState(_states[key]);   
    
}
