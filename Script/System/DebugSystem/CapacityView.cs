using System;
using UnityEngine;

[Serializable]
public class CapacityView : IData<CapacityData>
{
    [SerializeField] float _value;

    public bool TryGetValue(out CapacityData data)
    {
        data = new CapacityData(_value);

        return true;
    }

    public void TrySetValue(in CapacityData data)
    {
        _value = data.value;
    }
}
