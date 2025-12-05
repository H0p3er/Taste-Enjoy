using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

[CreateAssetMenu(fileName = "Recipe_", menuName = MenuNameScriptableObject.CookingSystem + "New Recipe")]
public class RecipeSO : ScriptableObject, 
    IReadonlyData<RecipeData>
{
    [SerializeField] string _recipeName;

    [SerializeField] IngredientListView _ingredient;

    [SerializeField] FlavorView _flavor;

    public bool TryGetValue(out RecipeData data)
    {
        _ingredient.TryGetValue(out IngredientListData ingredientsData);

        _flavor.TryGetValue(out FlavorData flavorData);

        data = new RecipeData(_recipeName, ingredientsData, flavorData);

        ingredientsData.Dispose();

        flavorData.Dispose();

        return true;
    }
}

[Serializable]
public class RecipeView : IData<RecipeData>
{
    [SerializeField] public string _name;

    [SerializeField] IngredientListView _ingredient;

    [SerializeField] FlavorView _flavor;

    public RecipeView()
    {
        _name = "New Recipe? Will it be good?";
        _ingredient = new IngredientListView();
        _flavor = new FlavorView();
    }

    public bool TryGetValue(out RecipeData data)
    {
        _ingredient.TryGetValue(out IngredientListData ingredientsData);

        _flavor.TryGetValue(out FlavorData flavorData);

        data = new RecipeData(_name, ingredientsData, flavorData);

        ingredientsData.Dispose();

        flavorData.Dispose();

        return true;
    }

    public void TrySetValue(in RecipeData data)
    {
        _name = data.name.ToString();
        _ingredient.TrySetValue(data.ingredient);
        _flavor.TrySetValue(data.flavor);
    }


    public bool IsEmpty => _ingredient.IsEmpty || _name == string.Empty;
}

public struct RecipeData : 
    INativeData,
    IComparable<IngredientListData>
{
    public FixedString128Bytes name;

    public readonly IngredientListData ingredient;

    public readonly FlavorData flavor;

    public RecipeData(string name, IngredientListData ingredient, FlavorData flavor)
    {
        this.name = new FixedString128Bytes(name);

        this.ingredient = new(ingredient, ingredient.allocator);

        this.flavor = new FlavorData(flavor, flavor.allocator);
    }

    public RecipeData(RecipeData recipe, Allocator allocator)
    {
        name = new FixedString128Bytes(recipe.name);
        ingredient = new(recipe.ingredient, allocator);
        flavor = new (recipe.flavor, allocator);
    }

    public readonly bool IsCreated => ingredient.IsCreated || flavor.IsCreated;

    public readonly void Dispose()
    {
        if (ingredient.IsCreated) ingredient.Dispose();
        if (flavor.IsCreated) flavor.Dispose();
    }

    public readonly int CompareTo(IngredientListData other)
    {
        int result = -1;

        float distance = MahattanDistance(other);

        if (distance < 0.2) result = 0;

        if (distance < 0.01) result = 1;

        return result;
    }


    public readonly float MahattanDistance(in IngredientListData other)
    {
        using IngredientListData normalizeSource = ingredient.NormalizeVolume;

        using IngredientListData normalizeOther = other.NormalizeVolume;

/*        Debug.Log("Normalize source:\n" + normalizeSource.ToString());

        Debug.Log("Normalize other:\n" + normalizeOther.ToString());
*/
        using var sourceVolume = ToHashVolume(normalizeSource,Allocator.Temp);

        using var targetVolume = ToHashVolume(normalizeOther, Allocator.Temp);

        var ingredientIdentifies = new NativeHashSet<IngredientIdentifyData>(sourceVolume.Count +  targetVolume.Count,Allocator.Temp);

        ingredientIdentifies.UnionWith(sourceVolume.GetKeyArray(Allocator.Temp));

        ingredientIdentifies.UnionWith(targetVolume.GetKeyArray(Allocator.Temp));

        float distance = 0f;

        foreach (var name in ingredientIdentifies)
        {
            float val1 = sourceVolume.TryGetValue(name, out var v1) ? v1 : 0f;
            float val2 = targetVolume.TryGetValue(name, out var v2) ? v2 : 0f;
            distance += Mathf.Abs(val1 - val2);
        }

        if (ingredientIdentifies.Count == 0f)
        {
            distance = 1f;
        } else {
            distance /= ingredientIdentifies.Count;
        }

/*        normalizeSource.Dispose();

        normalizeOther.Dispose();

        sourceVolume.Dispose();

        targetVolume.Dispose();
*/
        ingredientIdentifies.Dispose();

        return distance;
    }

    private readonly NativeHashMap<IngredientIdentifyData,float> ToHashVolume(in IngredientListData ingredientList, Allocator allocator)
    {
        NativeHashMap<IngredientIdentifyData, float> sourceVolume = new (ingredientList.Length, allocator);

        for (int i = 0; i < ingredientList.Length; i++)
        {
            sourceVolume.Add(ingredientList[i].identify, ingredientList[i].volume.value);
        }

        return sourceVolume;
    }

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