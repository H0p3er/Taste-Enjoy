using System;
using Unity.Collections;
using UnityEngine;

[Serializable]
public class IngredientView : IData<IngredientData>
{
    [SerializeField] IngredientIdentifyView _identify;

    [SerializeField] FlavorView _flavor;

    [SerializeField] VolumeView _volume;

    [SerializeField] IngredientCookableView _cookableData;

    public IngredientView()
    {
        _identify = new IngredientIdentifyView();

        _flavor = new FlavorView();

        _volume = new VolumeView();

        _cookableData = new IngredientCookableView();

    }

    public bool TryGetValue(out IngredientData data)
    {
        _identify.TryGetValue(out IngredientIdentifyData identify);
        _flavor.TryGetValue(out FlavorData flavor);
        _volume.TryGetValue(out VolumeData volume);
        _cookableData.TryGetValue(out IngredientCookableData cookableData);
        data = 
            new IngredientData(
                identify,
                flavor,
                volume,
                cookableData,
                Allocator.TempJob
            );

        flavor.Dispose();

        return true;
    }

    public void TrySetValue(in IngredientData data)
    {
        _identify?.TrySetValue(data.identify);
        _flavor?.TrySetValue(data.flavor);
        _volume?.TrySetValue(data.volume);
        _cookableData?.TrySetValue(data.cookableData);
    }
}
