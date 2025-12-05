using System;
using System.Text;
using Unity.Collections;
using Unity.VisualScripting;
/// <summary>
/// Runtime Data of Ingredient
/// </summary>
public struct IngredientData : 
    IEquatable<IngredientData>,
    INativeData
{

    public readonly IngredientIdentifyData identify;

    public FlavorData flavor;

    public VolumeData volume;

    public IngredientCookableData cookableData;



    public IngredientData(IngredientData clone, Allocator allocator)
    {
        flavor = new FlavorData(clone.flavor, allocator);
        cookableData = clone.cookableData;
        volume = clone.volume;
        identify = clone.identify;
    }

    public IngredientData(
        IngredientIdentifyData indentify,
        FlavorData flavor,
        VolumeData volume,
        IngredientCookableData cookableData,
        Allocator allocator)
    {
        this.flavor = new FlavorData(flavor, allocator);
        this.cookableData = cookableData;
        this.volume = volume;
        this.identify = indentify;
    }


    public readonly bool Equals(IngredientData other)
    {
        return identify.Equals(other.identify); 

    }

    public readonly override int GetHashCode()
    {
        return HashCode.Combine(identify);
    }

/*    public MixedIngredient Add(IngredientData target)
    {
        MixedIngredient result = new();
        result += target;
        result += this;
        return result;
    }*/

/*    public void Save() => instance.TrySetData(this);
*/

    public override string ToString()
    {
        StringBuilder stringBuilder = new();

        stringBuilder.AppendLine("Ingredient:" + identify.name);
        stringBuilder.AppendLine("\n Volume:" + volume);
        stringBuilder.AppendLine("\n CookingTime:" + cookableData.cookingTime);
        return stringBuilder.ToSafeString();
    }

    public readonly bool IsCreated => flavor.IsCreated;

    public readonly void Dispose()
    {  
        if (flavor.IsCreated) flavor.Dispose();
    }
}

