using System;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Vegetable", menuName = "ScriptableObjects/Ingredients/Type/Vegetable")]
public class VegetableDataSO : IngredientDataSO, IReadonlyData<PickableData>
{
    public PickableData pickupData = new ();

    private void OnValidate()
    {
        _ingredientType = IngredientIdentifyData.Type.Vegetable;
    }

    public bool TryGetValue(out PickableData data)
    {
        data = pickupData;
        return true;
    }

    public void Spawn(Vector3 position)
    {
        GameObject gameObject = new (
            ingredientName, 
            typeof(Vegetable)
            
            );

        gameObject.transform.position = position;
    }
}


