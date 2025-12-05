using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "ScriptableObjects/New Dialogue")]
public class DialogueLine : ScriptableObject
{
    public int Id  => GetHashCode();

    public enum State { NotStarted, Ongoing, Completed, Failed };

    public enum Event { Stop, MoveNext, };

    public string characterName;

    [TextArea(2, 5)]
    public string sentence;

    public DialogueLine.State currentState;


    public DialogueLine(string characterName, string sentence)
    {
        this.characterName = characterName;
        this.sentence = sentence;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(characterName, sentence);
    }
}




public abstract class Node<Result>
{
    public enum Status { Success, Failure, Running }

    public readonly string _name;

    public readonly List<Node<Result>> _nodes = new();
 
    public readonly Result _value;

    protected int _currentIndex = 0;  

    public Status _currentStatus { get; set; }

    public Node(string name, Result value)
    {
        _name = name;
        _value = value;
    }

    public void AddNode(Node<Result> node) => _nodes.Add(node);

    public virtual Node<Result> Process() => _nodes[_currentIndex].Process();

    public virtual void Next() => _currentIndex++;

    public virtual void Reset()
    {
        _currentIndex = 0;

        foreach (var item in _nodes)
        {
            item.Reset();
        }

    }
}

public class Leaf<T> : Node<T>
{
    readonly ConditionNode<T> _stratergy;

    public Leaf(string name, ConditionNode<T> stratergy, T value) : base(name, value)
    {
        _stratergy = stratergy;
    }

    public override Node<T> Process()
    {
        return _stratergy.Process();
    }
}

public class Sequence<T> : Node<T>
{
    public Sequence(string name, T value) : base(name, value)
    {

    }


    public override Node<T> Process()
    {
        if (_currentIndex < _nodes.Count)
        {
            Node<T> result = _nodes[_currentIndex].Process();
            switch (result._currentStatus)
            {
                case Status.Running:
                    _currentStatus = Status.Running;
                    return result;
                case Status.Failure:
                    Reset();
                    _currentStatus = Status.Failure;
                    break;
                default:
                    _currentIndex++;
                    _currentStatus = _currentIndex == _nodes.Count ? Status.Success : Status.Failure;                                   
                    break;           
            }

            return this;
        }

        Reset();
        _currentStatus = Status.Success;
        return this;
    }
}



public class Selector<T> : Node<T>
{
    ConditionNode<T> _condition;

    public Selector(string name, T value) : base(name, value)
    {

    }
 

    public override Node<T> Process()
    {
        if (_currentIndex < _nodes.Count)
        {
            Node<T> result = _nodes[_currentIndex].Process();
            switch (result._currentStatus)
            {
                case Status.Running:
                    _currentStatus = Status.Running;
                    return result;
                    
                case Status.Success:
                    Reset();
                    _currentStatus = Status.Success;
                    break;

                default:
                    _currentIndex++;
                    _currentStatus = Status.Running;
                    break;
                  
            }
            return this;
        }

        Reset();
        _currentStatus = Status.Failure;
        return this;
    }


}


public class BehaviorTree<T> : Node<T>
{
    public BehaviorTree(string name, T value) : base(name, value)
    {

    }

    public override Node<T> Process()
    {
        while (_currentIndex < _nodes.Count)
        {
            var result = _nodes[_currentIndex].Process();

            if (result._currentStatus != Status.Success) return result;

            _currentIndex++;
        }

        _currentStatus = Status.Success;
        return this;
    }

}

public class ConditionNode<T> : Node<T>
{
    public readonly string name;

    Func<bool> _predicate;

    readonly Node<T> _node;

    public ConditionNode(string name, Func<bool> predicate, Node<T> node) : base(name, node._value)
    {
        this.name = name;
        this._node = node;
        this._predicate = predicate;
    }

    public override Node<T> Process()
    {
        if (_predicate()) _node._currentStatus = Node<T>.Status.Success;
        else _node._currentStatus = Node<T>.Status.Failure;

        return _node;
    }

    public override void Reset()
    {
        _predicate = null;
    }

}



public class ExpressionTree<T> : Node<T>
{
    public ExpressionTree(string name, T value) : base(name, value)
    {

    }

    public override Node<T> Process()
    {
        while (_currentIndex < _nodes.Count)
        {
            var result = _nodes[_currentIndex].Process();

            if (result._currentStatus == Status.Success) return result;

            _currentIndex++;
        }

        _currentStatus = Status.Success;
        return this;

    }

}