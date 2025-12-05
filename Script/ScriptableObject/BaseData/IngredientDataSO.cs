using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

[Serializable]
public class IngredientDataSO : ScriptableObject,
    IReadonlyData<SFXData>,
    IReadonlyData<VolumeData>,
    IReadonlyData<FlavorData>,
    IReadonlyData<IngredientIdentifyData>,
    IReadonlyData<IngredientCookableData>
{
    [SerializeField] public GameObject prefab;

    [SerializeField] public string ingredientName;

    [SerializeField] protected int _id;

    [SerializeField] protected VolumeView _volume = new();

    [SerializeField] protected IngredientIdentifyData.Type _ingredientType;

    [SerializeField] protected IngredientCookableView _cookableData = new();

    [SerializeField] protected string sfxAddress;

    [SerializeField] protected FlavorDataSO _flavorSO;

    [SerializeField] float changeStateTime;

    [SerializeField] List<IngredientState> state;


    public bool TryGetValue(out SFXData data)
    {
        data = new SFXData(sfxAddress);
        return true;
    }

    public bool TryGetValue(out VolumeData data)
    {   
        return _volume.TryGetValue(out data);
    }

    public bool TryGetValue(out FlavorData data)
    {
        _flavorSO.TryGetValue(out data);
        return true;
    }

    public bool TryGetValue(out IngredientIdentifyData data)
    {
        data = new (ingredientName, _ingredientType);
        return true;
    }

    public bool TryGetValue(out IngredientCookableData data)
    {
        return _cookableData.TryGetValue(out data);
    }

    /*    public override bool Equals(object obj)
        {
            if (obj == null) return false;

            if (obj is IngredientDataSO ingredient)
            {
                if (ingredientName.Trim().Equals(ingredient.ingredientName.Trim())) return true;
            };

            return false;

        }*/

    /*    public override int GetHashCode()
        {
            return HashCode.Combine(ingredientName);
        }
    */

}