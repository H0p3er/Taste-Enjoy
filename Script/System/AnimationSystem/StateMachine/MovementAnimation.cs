using System;
using System.Collections.Generic;
using UnityEngine;


public class MovementAnimation : StateMachine<Character>
{
    [SerializeField] Animator animator;

    EnumConvert<CharacterMoveState, State<Character>> _states = new ();
    private void Awake()
    {
        animator = GetComponent<Animator> ();

        if (TryGetComponent<Character>(out Character character))
        {
            _states.Register(CharacterMoveState.Waking, new CharacterWalking(character, this, animator));
            _states.Register(CharacterMoveState.Standing, new CharacterStanding(character, this, animator));   
        }    
    }

    private void Start()
    {
        ChangeState(CharacterMoveState.Standing);
    }

    public void ChangeState(CharacterMoveState key) => base.ChangeState(_states.Get(key));

}

