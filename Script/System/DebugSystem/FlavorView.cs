
using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

[Serializable]
public class FlavorView : IData<FlavorData>
{
    [SerializeField] List<TasteView> flavors;

    public FlavorView() { 
        flavors = new List<TasteView>(); 
    }

    public void Add(TasteView taste)
    {
        flavors.Add(taste);
  /*      taste.Parent = this;*/
    }

    public bool TryGetValue(out FlavorData data)
    {
        data = new(flavors, Allocator.TempJob);
        return true;
    }

    public void TrySetValue(in FlavorData data)
    {
        flavors.Clear();
        for (int i = 0; i < data.taste.Length; i++)
        {
            TasteView tmp = new ();
            tmp.TrySetValue(data.taste[i]);
            flavors.Add(tmp);
        }
    }
}
