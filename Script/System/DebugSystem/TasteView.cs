
using System;
using UnityEngine;

[Serializable]
public class TasteView : IData<TasteData>
{
/*
    [SerializeReference] FlavorData _flavorData;*/
    [SerializeField] string _tasteName;
    [SerializeField, Range(0,1)] float _value;

    public TasteView()
    {
        _tasteName = string.Empty;
        _value = 0;
    }

    public TasteView(string tasteName, float value)
    {
        this._tasteName = tasteName;
        this._value = value;
    }

  /*  public FlavorData Parent { get => _flavorData; set => _flavorData = Parent; }*/

    public bool TryGetValue(out TasteData data)
    {
        data = new TasteData(_tasteName, _value);
        return true;
    }

    public void TrySetValue(in TasteData data)
    {
        _tasteName = data.tasteName.ToString();
        _value = data.value;
    }
}

