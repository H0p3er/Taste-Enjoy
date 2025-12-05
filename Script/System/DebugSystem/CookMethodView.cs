using System;
using System.Collections.Generic;
using TasteEnjoy.CookingSystem.Tool;
using Unity.Collections;
using UnityEngine;

[Serializable]
public class CookMethodView : IData<CookMethodData>
{
    [SerializeField] public string _methodName;
    [SerializeField] public LiquidLevel _liquidLevel;
    [SerializeField] public IngredientListView _ingredient;

    public CookMethodView()
    {
        _methodName = "Undentified";
        _liquidLevel = LiquidLevel.None;
        _ingredient = new ();
    }

    public override bool Equals(object obj)
    {
        if (obj == null) return false;

        if (obj is CookMethodView method)
        {
            if (_methodName.Equals(method._methodName)) return true;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_methodName);
    }

    public bool TryGetValue(out CookMethodData data)
    {
        data = new CookMethodData();
        return true;
    }

    public void TrySetValue(in CookMethodData data)
    {
        throw new NotImplementedException();
    }
}



public struct CookMethodData
{
    public FixedString128Bytes _methodName;
    public LiquidLevel _liquidLevel;
    public IngredientListData _ingredient;

    public CookMethodData(string methodName, LiquidLevel liquidLevel, IngredientListView ingredient)
    {
        _methodName = methodName;
        _liquidLevel = liquidLevel;

        ingredient.TryGetValue(out _ingredient);

       /* _ingredient = new(ingredient, Allocator.Temp);*/

    }

/*    public CookMethodData(string methodName, LiquidLevel liquidLevel, IngredientListData _ingredient)
    {
        _methodName = methodName;
        _liquidLevel = liquidLevel;
        _ingredient = new(_ingredient);

    }*/

    public override bool Equals(object obj)
    {
        if (obj == null) return false;

        if (obj is CookMethodView method)
        {
            if (_methodName.Equals(method._methodName)) return true;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_methodName);
    }
}

public enum CookingMethod
{
    Raw,
    Boil, /// Luộc
    Stirfry
}

/*    private static readonly Dictionary<UnitType, List<UnitType>> counterMap = new()
    {
        { UnitType.Sword, new() { UnitType.Bow } },
        { UnitType.Bow, new() { UnitType.Spear } },
        { UnitType.Spear, new() { UnitType.Sword } },
        { UnitType.Fire, new() { UnitType.Earth, UnitType.Magic } },
        { UnitType.Water, new() { UnitType.Fire } },
        { UnitType.Magic, new() { UnitType.Sword } }
    };

    public static bool IsCounter(UnitType attacker, UnitType defender)
    {
        return counterMap.TryGetValue(attacker, out var counters) && counters.Contains(defender);
    }

    public static float GetDamageMultiplier(float flavor1, float flavor2)
    {
        if (IsCounter(attacker, defender))
            return 1.5f;
        else if (IsCounter(defender, attacker))
            return 0.75f;
        else
            return 1f;
    }*/