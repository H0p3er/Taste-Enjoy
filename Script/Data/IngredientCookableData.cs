
using System;
using UnityEngine;
public struct IngredientCookableData 
{
    public float cookingTime;

    public IngredientCookableData(float cookingTime)
    {
        this.cookingTime = cookingTime;
    }

    public readonly bool IsCooked => cookingTime <= 0;

}

public readonly struct CookingPotCookableData
{
    public readonly Fire fireLevel;

    public CookingPotCookableData(Fire fireLevel)
    {
        this.fireLevel = fireLevel;
    }

    public readonly bool IsCooking => fireLevel > 0;
}


public enum Fire
{
    None = 0,
    LowHeat = 1,
    MediumHeat = 2,
    HighHeat = 3,
}

[Serializable]
public class IngredientCookableView : IData<IngredientCookableData>
{
    [SerializeField] float cookingTime;

    public bool TryGetValue(out IngredientCookableData data)
    {
        data = new IngredientCookableData(cookingTime);
        return true;
    }

    public void TrySetValue(in IngredientCookableData data)
    {
        cookingTime = data.cookingTime;
    }
}

[Serializable]
public class CoookingPotCookableView : IData<CookingPotCookableData>
{
    [SerializeField] Fire fire;

    public bool TryGetValue(out CookingPotCookableData data)
    {
        data = new CookingPotCookableData(fire);
        return true;
    }


    public void TrySetValue(in CookingPotCookableData data)
    {
        fire = data.fireLevel;
    }
}