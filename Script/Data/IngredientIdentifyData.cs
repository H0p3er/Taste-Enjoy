using System;
using Unity.Collections;

public readonly struct IngredientIdentifyData : IEquatable<IngredientIdentifyData>
{
    [Serializable]
    public enum Type
    {
        Default,
        Liquid,
        Meat,
        Spices,
        Vegetable,
    }

    public readonly FixedString128Bytes name;

    public readonly Type type;

    public IngredientIdentifyData(string name,Type type)
    {
        this.name = name;
        this.type = type;
    }

    public IngredientIdentifyData(FixedString128Bytes name, Type type)
    {
        this.name = name;
        this.type = type;
    }

    public readonly bool IsMainIngredient => type == IngredientIdentifyData.Type.Meat || type == IngredientIdentifyData.Type.Vegetable;

    public readonly bool IsLiquid => type == IngredientIdentifyData.Type.Liquid;

    public readonly bool IsSpices => type == IngredientIdentifyData.Type.Spices;


    public bool Equals(IngredientIdentifyData other)
    {
        return name.Equals(other.name) && type == other.type;
    }
}

