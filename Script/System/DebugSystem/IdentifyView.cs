using System;
using UnityEngine;

[Serializable]
public class IdentifyView : IData<IdentifyData>
{
    [SerializeField] int _id;

    [SerializeField] string _name;

    public bool TryGetValue(out IdentifyData data)
    {
        data = new IdentifyData(_id, _name);
        return true;
    }

    public void TrySetValue(in IdentifyData data)
    {
        _id = data.id;
        _name = data.name.ToString();
    }
}

