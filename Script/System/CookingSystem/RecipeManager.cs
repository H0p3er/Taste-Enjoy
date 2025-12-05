using KBCore.Refs;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "New Recipe Manager", menuName = MenuNameScriptableObject.CookingSystem + "New Recipe Manager")]
public class RecipeManagerSO : ScriptableObject
{
    [SerializeField] List<RecipeSO> _recipes = new ();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ingredientData"></param>
    /// <returns></returns>
    public (bool,RecipeData) IsRecipe(in IngredientListData ingredientData)
    {
        float distance = 1f;

        bool flag;

        RecipeData result = default;

        for (int i = 0; i < _recipes.Count; i++)
        {
      
            _recipes[i].TryGetValue(out RecipeData recipe);

            float tmpDistance = recipe.MahattanDistance(ingredientData);

            if (tmpDistance < distance)
            {
                if (result.IsCreated) result.Dispose();
                result = new(recipe, Allocator.Temp);
                distance = tmpDistance;
            }

            recipe.Dispose();
        }

        if (distance  < 0.2f) {           
            flag = true;
        } else
        {
            flag = false;
        }
         
        return (flag, result);
    }



    /*
        public CookMethod GetCookMethod(CookingPotData cookingTool, MixedIngredient mixIngredients)
        {     
            float minDistance = float.MaxValue;

            CookMethod cookMethod = new ();

            _sampleLiquid.ForEach(item =>
            {
                MixedIngredient mixedIngredient = new(item._ingredient.GetLiquid());
                float distance = mixedIngredient.NormalizeVolume.EuclideanDistance(mixIngredients.GetLiquid().NormalizeVolume);
                if (distance < minDistance && item._liquidLevel == cookingTool.liquidLevel)
                {
                    minDistance = distance;
                    cookMethod = item;
                }
            });

            return cookMethod;
        }
    */


    /*    public static DishQuality CaculateDishQuality(List<Ingredient> ingredients)
        {
            DishQuality dishQuality = new DishQuality();

            ingredients.ForEach(item => {
                if (item._cookingTime.CheckCookingTime()) dishQuality += item._ingredientQuality;
            });
            return dishQuality;
        }*/
}

public class CookMethodBuilder
{

}

public static class MenuNameScriptableObject
{
    public const string CookingSystem = "ScriptableObjects/CookingSystem/";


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