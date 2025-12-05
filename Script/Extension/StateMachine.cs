
using UnityEngine;

/// <summary>
/// 
/// </summary>
/// <typeparam name="A">Context</typeparam>
public abstract class State<A>
{
    protected A _owner;
  
    public State(A owner)
    {
        _owner = owner;
    }

    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void Exit() { }

}


public class StateMachine<A> : MonoBehaviour
{
    protected State<A> _currentState;

    public virtual void ChangeState(State<A> newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState?.Enter();
    }

    public virtual void Update() => _currentState?.Update();

}
