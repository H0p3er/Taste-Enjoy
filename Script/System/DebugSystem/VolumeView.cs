using System;
using UnityEngine;

[Serializable]
public class VolumeView : IData<VolumeData>
{
    [SerializeField] float value;

    public bool TryGetValue(out VolumeData data)
    {

        data = new VolumeData(value);
        return true;
    }

    public void TrySetValue(in VolumeData data)
    {
        value = data.value;
    }

}
