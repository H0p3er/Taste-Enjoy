using NUnit.Framework;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

public class CookingPotContainerSystem : MonoBehaviour,
    IData<IngredientListData>,
    IReadonlyData<VolumeData>,
    IData<CapacityData>,
    IPlaceable
{
    public event UnityAction<float> Volume = delegate {  };

    [SerializeField] CapacityView _capacity;

    [SerializeField] IngredientListView _list;
    public GameObject Instance => gameObject;

    private void Awake()
    {
        _list = new ();
        _capacity = new ();

    }

    private void Start()
    {
        InvokeVolume();
    }

    private void InvokeVolume()
    {
        _list.TryGetValue(out IngredientListData ingredientListRTD);

        _capacity.TryGetValue(out CapacityData capacity);

        float volume = GetLiquidRatio(ingredientListRTD, capacity.value);

        Volume.Invoke(volume);

        ingredientListRTD.Dispose();
    }


    public void Clear()
    {
        _list.Clear();
        InvokeVolume();
    }

    public bool TryGetValue(out IngredientListData data)
    {
        return _list.TryGetValue(out data);
    }

    public bool TryGetValue(out VolumeData data)
    {
        TryGetValue(out IngredientListData tmp);

        data = tmp.Volume;

        tmp.Dispose();

        return true;
    }

    public void TrySetValue(in IngredientListData data)
    {
        _list.TrySetValue(data);
    }


    public LiquidLevel GetLiquidLevel(IngredientListData mixedIngredient, float volumeCapacity)
    {
        float rate = GetLiquidRatio(mixedIngredient, volumeCapacity);

        if (rate > 0.5) return LiquidLevel.High;

        if (rate > 0.25) return LiquidLevel.Middle;

        if (rate > 0.05) return LiquidLevel.Low;

        return LiquidLevel.None;
    }

    public float GetLiquidRatio(in IngredientListData mixedIngredient, float volumeCapacity)
    {
        IngredientListData liquid = mixedIngredient.GetLiquid(Allocator.Temp);

        float result = liquid.Volume.value / volumeCapacity;

        liquid.Dispose();

        return result;
    }

    public bool TryGetValue(out CapacityData data)
    {
        return _capacity.TryGetValue(out data);
    }

    public void TrySetValue(in CapacityData data)
    {
        _capacity.TrySetValue(data);
    }

    public void OnPlace<T>(T interactable) where T : IInteractable
    {
      /*  Debug.Log(interactable + ": Onplace");*/

        if (interactable.Instance.TryGetComponent(out IData<IngredientData> ingredientData))
        {
            ingredientData.TryGetValue(out IngredientData ingredient);

            _list.TryGetValue(out IngredientListData ingredientList);

            _capacity.TryGetValue(out CapacityData capacity);

            if (!IsFull(capacity, ingredient.volume + ingredientList.Volume))
            {
                ingredientList += ingredient;

                _list.TrySetValue(ingredientList);

                InvokeVolume();
            } 

            ingredientList.Dispose();

            ingredient.Dispose();

        }
    }


    public bool IsFull(in CapacityData capacity, in VolumeData volumeData)
    {
        return volumeData.value > capacity.value;
    }
}
