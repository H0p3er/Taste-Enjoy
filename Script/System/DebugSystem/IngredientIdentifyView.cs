using System;
using UnityEngine;

[Serializable]
public class IngredientIdentifyView : IData<IngredientIdentifyData>
{
    [SerializeField] string _identify;

    [SerializeField] IngredientIdentifyData.Type _type;

    public bool TryGetValue(out IngredientIdentifyData data)
    {
        data = new (_identify, _type);

        return true;
    }

    public void TrySetValue(in IngredientIdentifyData data)
    {
        _identify = data.name.ToString();
        _type = data.type;

    }   
}

