using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Ingredients", menuName = "ScriptableObjects/List/Ingredients")]
public class IngredientsSpawnSO : ScriptableObject
{
    public List<IngredientDataSO> List;

    public void CreateIngredient(string Name)
    {
        Instantiate<GameObject>((List.Find(instance => instance.ingredientName == Name)).prefab);
    }
    
}
