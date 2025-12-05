using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class IngredientState
{
    [SerializeField] public string _stateName;
    [SerializeField] public bool _isEdible;
    [SerializeField] public Mesh _mesh;
    [SerializeField] public PhysicMaterial _physicMaterial;
    [SerializeField] public Material _material;
}






/*
public class IngredientRawState : Chain<Ingredient>
{
    public override void Process(IFilterData<Ingredient> filter)
    {
        
    }

}


public class IngredientCookedState : Chain<Ingredient>
{


    public override void Process(IFilterData<Ingredient> filter)
    {

    }
}
*/



public class ChainFactory
{
    SpecialTaste Flavor { get; set; }
}


public enum SpecialTaste
{
    Sickly, // Vị tanh
    Minty, // Vị bạc hà
    Honeyed, // Vị ngọt mật ong
    Garlicky, // Vị tỏi
}



/// <summary>
/// Các trạng thái của món ăn
/// </summary>
/*public enum IngredientQuality
{
    Fresh, // Tươi
    Mouldy, // Mốc
}*/

public enum DishStatus
{
    Overcook, // Nấu quá lửa
    Cool, // Nguội
    Fresh, // Tươi
    Moudy, // Mốc
    Raw, // Sống
}
