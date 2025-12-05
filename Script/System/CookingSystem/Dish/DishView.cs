using System;
using Unity.Collections;
using UnityEngine;

[Serializable]
public class DishView : IData<DishData>
{
    /// <summary>
    /// Name of Dish
    /// </summary>
    [SerializeField] string dishName;

    [SerializeField] CookMethodView _cookMethod;

    [SerializeField] RecipeView _ingredient;

    public DishView()
    {
        dishName = "Nothing there";
        _ingredient = new();
    }

    public string GetName()
    {


        return dishName;
    }

    public bool TryGetValue(out DishData data)
    {
        _ingredient.TryGetValue(out RecipeData ingredientListData);

        _cookMethod.TryGetValue(out CookMethodData cookMethodData);

        data = new DishData(ingredientListData, Allocator.TempJob);

        ingredientListData.Dispose();

        return true;
    }

    public void TrySetValue(in DishData data)
    {
        throw new NotImplementedException();
    }
}

public struct DishData : INativeData
{
    public readonly FixedString128Bytes name;

    public RecipeData recipe;

    public DishData(RecipeData ingredientList, Allocator allocator)
    {
        this.recipe = new(ingredientList, allocator);
        name = new FixedString128Bytes();
    }

    public readonly bool IsCreated => recipe.IsCreated;

    public readonly void Dispose()
    {
        recipe.Dispose();
    }

/*    public FixedString128Bytes GetName()
    {
       *//* return ingredients[0].identify.name + " With " + ingredients[1].identify.name;*//*
    }*/

}
