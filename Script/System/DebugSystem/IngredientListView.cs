using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

[Serializable]
public class IngredientListView : IData<IngredientListData>
{
    [SerializeField] List<IngredientView> _list;

    public IngredientListView()
    {
        _list = new List<IngredientView>();
    }

    public bool TryGetValue(out IngredientListData data)
    {
        data = new IngredientListData(_list, Allocator.TempJob);
        return data.IsCreated;
    }

    public void TrySetValue(in IngredientListData data)
    {
        _list.Clear();

        if (!data.IsCreated) return;

        for (int i = 0; i < data.Length; i++)
        {
            IngredientView ingredientView = new ();

            ingredientView.TrySetValue(data.list[i]);

            _list.Add(ingredientView);
        }

    }

    public void Clear()
    {
        _list.Clear();
    }

    public bool IsEmpty => _list.Count == 0;

/*
    private void IngredientRemove(in IngredientListData data)
    {
        List<IngredientView> removeIndex = new();

        for (int i = 0; i < _list.Count; i++)
        {
            _list[i].TryGetValue(out IngredientData temp);

            if (!data.list.SafeContains(temp))
            {
                removeIndex.Add(_list[i]);
            }
            temp.Dispose();
        }

        _list.RemoveAll((tmp) => removeIndex.Contains(tmp));
    }

    private void IngredientChange(in IngredientListData data)
    {
        for (int i = 0; i < _list.Count; i++)
        {
            for (int j = 0; j < data.list.Length; j++)
            {
                _list[i].TryGetValue(out IngredientData temp);

                if (data.list[i].Equals(temp))
                {
                    _list[i].TrySetValue(temp);
                }

                temp.Dispose();
            }
        }
    }

    private void IngredientAdd(in IngredientListData data)
    {
        TryGetValue(out IngredientListData listData);

        for (int i = 0; i < data.Length; i++)
        {
            if (!listData.list.SafeContains(data.list[i]))
            {
                IngredientView ingredientView = new ();

                ingredientView.TrySetValue(data.list[i]);

                _list.Add(ingredientView);
            }
        }

        listData.Dispose();

    }*/

}
