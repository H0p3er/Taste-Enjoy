using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class GameEvent
{

    public string eventName;

    public GameEvent.State eventState;

    [SerializeField ,Range(0,1)] float _baseRate;

    [SerializeField] Dictionary<GameEvent, float> _relationEvent { get; }

   

    public void AddRelation(GameEvent gameEvent, float rate)
    {
        _relationEvent.Add(gameEvent, rate);
    }

    public void TryGet(string name)
    {

    }

    public float Rate(){
        float result = _baseRate;

        foreach (var item in _relationEvent)
        {
       
        }

        float rateValue = 0;

        result = 1 - 100 / (100 + rateValue);
        return result * 100;
    } 


    public UnityAction EventTrigger = delegate { };

    public void Trigger()
    {
        if (Random.value < _baseRate) EventTrigger.Invoke();
    }


    public bool IsIndependance(GameEvent gameEvent)
    {
        return _relationEvent.ContainsKey(gameEvent);
    }


    public GameEvent Add(string eventName , GameEvent target)
    {
        GameEvent result = new GameEvent();


        result._baseRate = _baseRate * (target.Rate() /100);

        return result;

    }


    public GameEvent Multiply(GameEvent target)
    {
        throw new System.NotImplementedException();
    }


    public enum State
    {
        Hold,
        End
    }

}

public class EventRelation
{

}