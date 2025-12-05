using UnityEngine;

[CreateAssetMenu(fileName = "Meat", menuName = "ScriptableObjects/Ingredients/Type/Meat")]
public class MeatDataSO : IngredientDataSO
{
    private void OnValidate()
    {
        _ingredientType = IngredientIdentifyData.Type.Meat;
    }

}
