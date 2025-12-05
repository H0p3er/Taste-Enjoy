using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
public class PlayerStatePooling
{
    /* ObjectPool<State> _playerStatePool;*/
}

/*public class GameManager : MonoBehaviour
{

    #region Singleton

    public static GameManager _instance;



    ObjectPool<IInteractionCommand> _interactionPool;
    ObjectPool<Ingredient> _ingredient;

    private void Awake()
    {
        _instance = this;


*//*        _ingredient = new ObjectPool<Ingredient>(
            createFunc: () => null,
            actionOnGet: bullet => bullet.Pickup(),
            actionOnRelease: bullet => bullet.Drop(),
            actionOnDestroy: bullet => Destroy(bullet.gameObject),
            collectionCheck: true,
            defaultCapacity: 20,
            maxSize: 100
        );*//*
    }

    #endregion
}
*/




/*public static class CommandPool
{
    #region Init Command

    #region Player
    public static PlayerPickupCommand pickUpCommand { get; } = new PlayerPickupCommand();
    public static PlayerPlaceingObjectCommand placingObjectCommand { get; } = new PlayerPlaceingObjectCommand();
    public static PlayerPouringDishCommand pouringDishCommand { get; } = new PlayerPouringDishCommand();
    public static PlayerPressButtonCommand playerPressButtonCommand { get; } = new PlayerPressButtonCommand();
    public static PlayerPouringWaterCommand pouringWaterCommand { get; } = new PlayerPouringWaterCommand();
    #endregion

    #region Interactable
    public static InteractableIdleCommand interactableIdleCommand { get; } = new InteractableIdleCommand();
    public static DecreaseCookTimeCommand decreaseCookTimeCommand { get; } = new DecreaseCookTimeCommand();
    public static ActiveCookCommand activeCookCommand { get; } = new ActiveCookCommand();
    #endregion

    #endregion

    static Dictionary<(Type, Type), Func<IInteractor, IInteractable, IInteractionCommand>> _interactions = new();

    public static void AddInteractionCommand<T1, T2>(Func<T1, T2, IInteractionCommand> factory)
        where T1 : IInteractor
        where T2 : IInteractable
    {
        _interactions.Add((typeof(T1), typeof(T2)), (a, b) => factory((T1)a, (T2)b));
    }


    public static IInteractionCommand GetInteractionCommand(IInteractor a, IInteractable b)
    {
        var key = (a.GetType(), b.GetType());

        if (_interactions.TryGetValue(key, out var factory)) return factory.Invoke(a, b);

        Debug.LogWarning($"⚠️ No interaction handler for {key.Item1.Name} + {key.Item2.Name}");
        return null;
    }

    public static void Init()
    {

        AddInteractionCommand<CookingPot, CookingPot>((source, target) => pouringWaterCommand);

  *//*      AddInteractionCommand<Ingredient, CookingPot>((source, target) => null);*//*

        AddInteractionCommand<CookingPot, GasPosition>((source, target) => null);

    *//*    AddInteractionCommand<GasButton, GasPosition>((source, target) => null);*//*

    }
}
*/