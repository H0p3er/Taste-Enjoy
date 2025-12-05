using KBCore.Refs;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Events;

[BurstCompile]
public partial struct IngredientListData :
    IAddable<IngredientListData, IngredientListData>,
    IAdditive<IngredientData, IngredientListData>,
    INativeListData<IngredientData>

{

    public Allocator allocator;

    public NativeList<IngredientData> list;

    public IngredientListData(Allocator allocator)
    {
        this.allocator = allocator;
        list = new(allocator);
    }

    public IngredientListData(List<IngredientView> ingredients, Allocator allocator)
    {
/*        name = new FixedString128Bytes();*/
        this.allocator = allocator;
        list = new(ingredients.Count, allocator);
        for (int i = 0; i < ingredients.Count; i++)
        {
            ingredients[i].TryGetValue(out IngredientData tmp);
            list.Add(tmp);
        }  
    }

    public IngredientListData(NativeList<IngredientData> ingredients, Allocator allocator)
    {
/*        name = new FixedString128Bytes();*/
        this.allocator = allocator;
        list = new(ingredients.Length, allocator);
        CopyFrom(ingredients, allocator);
    }

    public IngredientListData(IngredientListData mixedIngredient, Allocator allocator) {
/*        name = new FixedString128Bytes();*/
        this.allocator = allocator;
        list = new(mixedIngredient.Length, allocator);
        CopyFrom(mixedIngredient.list, allocator);
    }

    [BurstCompile]
    public void CopyFrom(NativeList<IngredientData> ingredients, Allocator allocator)
    {
        if (!list.IsCreated)
        {
            Debug.Log("Memory is not Created");
            return;
        }

        for (int i = 0; i < ingredients.Length; i++)
        {
            list.Add(new(ingredients[i], allocator));
        }
    }

    [BurstCompile]
    private FlavorData GetFlavor()
    {
        FlavorData result = new(allocator);

        VolumeData volume = new (0f);

        for (int i = 0; i < list.Length; i++)
        {
            FlavorData temp = FlavorUtil.Merge(result, list[i].flavor, volume, list[i].volume,allocator);

            result.Dispose();

            result = temp;

            volume += list[i].volume;
        }
/*
        Debug.Log("Merge Flavor:\n" + result.ToString());*/


        return result;
    }

    [BurstCompile]
    private readonly VolumeData GetVolume()
    {
        float sum = 0f;

        foreach (var item in list) sum += item.volume.value;

        return new VolumeData(sum);
    }

    [BurstCompile]
    public readonly IngredientListData DivideVolume(float target)
    {
        IngredientListData result = new (this, allocator);

        for (int i = 0; i < result.Length; i++)
        {
            IngredientData tmp = new (result[i], allocator);

            tmp.volume /= target;

            result[i].Dispose();

            result[i] = tmp;
        }    

        return result;
    }

    [BurstCompile]
    public IngredientListData Add(IngredientListData target)
    {
        IngredientListData result = new(allocator);

        result.CopyFrom(this.list, allocator);

        result.CopyFrom(target.list, allocator);

        this.Dispose();

        target.Dispose();

        return result;
    }

    [BurstCompile]
    public IngredientListData Add(IngredientData target)
    {
/*        Debug.Log("Add");*/
        if (list.Contains(target)) {

            int index = list.SafeFindIndex(target);

            IngredientData tmp = new (list[index], allocator);

            tmp.volume += target.volume;

            list[index].Dispose();

            list[index] = tmp;

        } else {
            IngredientData ingredient = new (target, allocator);

            list.Add(ingredient);
        }
        return this;
    }

    [BurstCompile]
    public IngredientListData Subtract(IngredientData target)
    {
        if (list.Contains(target))
        {

            int index = list.SafeFindIndex(target);

            if (list[index].volume > target.volume)
            {
                IngredientData tmp = new(list[index], allocator);

                tmp.volume -= target.volume;

                list[index].Dispose();

                list[index] = tmp;

            } else {
                list[index].Dispose();

                list.RemoveAt(index);
            }
   
        }
        return this;
    }


    [BurstCompile]
    public bool IsCooked() {
        IngredientListData mainIngredients = GetMainIngredient(Allocator.Temp);

        if (mainIngredients.Length == 0) {
            mainIngredients.Dispose();
            return false;
        }

        bool flag = true;

        foreach (var item in mainIngredients.list)
        {
            if (!item.cookableData.IsCooked) {
                flag = false;
                break;      
            }  
        }
            

        if (mainIngredients.IsCreated) mainIngredients.Dispose();

        return flag;
    }

    [BurstCompile]
    public bool ContainLiquid(out IngredientListData datas)
    {
        IngredientListData liquid = GetLiquid(Allocator.Temp);

        if (liquid.Length == 0) {
            datas = default;
            return false;
        }

        datas = liquid;
        return true;
    }

    [BurstCompile]
    public bool ContainSpices(out IngredientListData datas)
    {
        IngredientListData spices = GetSpices(Allocator.Temp);

        if (spices.Length == 0) {
            datas = default;
            return false;

        }
        datas = spices;
        return true;
    }

    public void Dispose()
    {
        for (int i = 0; i < list.Length; i++)
        {
            if (list[i].IsCreated) {
                list[i].Dispose();
                list[i] = default;
            }            
        }

        if (list.IsCreated) {
            list.Clear();
            list.Dispose();
            list = default;
        }    
    }



    public FlavorData Flavor => GetFlavor();
    public readonly VolumeData Volume => GetVolume();

    public readonly int Length => list.Length;
    public readonly bool IsEmpty => list.IsEmpty;
    public readonly bool IsCreated => list.IsCreated;

    public readonly IngredientListData NormalizeVolume => GetNormalizeVolume(allocator);

    public IngredientData this[int index] { get => list.ElementAt(index); set => list.ElementAt(index) = value;  }

    public static IngredientListData operator +(IngredientListData source, IngredientData target) => source.Add(target);

    public static IngredientListData operator -(IngredientListData source, IngredientData target) => source.Subtract(target);
}

public partial struct IngredientListData
{
    public void MixSpicesAndLiquid()
    {
        IngredientListData spices = GetSpices(Allocator.Temp);
        IngredientListData liquids = GetLiquid(Allocator.Temp);

        for (int i = 0; i < liquids.Length; i++)
        {
            IngredientData liquid = liquids[i];
            liquid.volume += (spices.Volume / liquids.Length);
            FlavorData flavor = FlavorUtil.Merge(
                liquid.flavor, 
                spices.Flavor,
                liquid.volume,
                spices.Volume,
                Allocator.Temp);

            liquid.flavor.Dispose();
            liquid.flavor = flavor;
        }

        for (int i = 0; i < spices.Length; i++)
        {
            this -= spices[i];
        }

        spices.Dispose();
        liquids.Dispose();
    }


    [BurstCompile]
    public readonly IngredientListData GetLiquid(Allocator allocator)
    {
        IngredientListData result = new(list, allocator);

        NativeList<int> indexTmp = new(list.Length, Allocator.Temp);

        for (int i = 0; i < result.Length; i++)
        {
            if (!result[i].identify.IsLiquid) indexTmp.Add(i);
        }

        result.list.SafeRemoveByIndexList(indexTmp);

        indexTmp.Dispose();

        return result;
    }

    [BurstCompile]
    public readonly IngredientListData GetNormalizeVolume(Allocator allocator)
    {
        return DivideVolume(Volume.value);
    }

    [BurstCompile]
    public readonly IngredientListData GetMainIngredient(Allocator allocator)
    {
        IngredientListData result = new(list, allocator);

        NativeList<int> removeIndex = new(result.Length, Allocator.Temp);

        for (int i = 0; i < list.Length; i++)
        {
            if (!list[i].identify.IsMainIngredient) removeIndex.Add(i);
        }

        result.list.SafeRemoveByIndexList(removeIndex);

        list.Sort(new IngredientVolumeDesc());  // Sort By Volume

        removeIndex.Dispose();

        return result;
    }


    [BurstCompile]
    public readonly IngredientListData GetSpices(Allocator allocator)
    {
        IngredientListData result = new(list, allocator);

        NativeList<int> indexTmp = new(list.Length, Allocator.Temp);

        for (int i = 0; i < result.Length; i++)
        {
            if (!result[i].identify.IsSpices) indexTmp.Add(i);
        }

        result.list.SafeRemoveByIndexList(indexTmp);

        indexTmp.Dispose();

        return result;
    }

}

public partial struct IngredientListData
{
    public readonly override string ToString()
    {
        if (!list.IsCreated) return "Ingredient list is not created";

        if (!list.IsCreated) return "No ingredient in list";

        StringBuilder builder = new ();

        foreach (var item in list)
        {
            builder.AppendLine("[" + item.identify.name + " ;Volume: " + item.volume);
        }


        return builder.ToString();
    }
}






[BurstCompile]
public struct IngredientListUtil
{

 


    public float EuclideanDistance(in IngredientListData source, in IngredientListData target)
    {
        NativeParallelHashMap<FixedString128Bytes, float> merge = 
            new (CountFromTwoList(source.list, target.list), Allocator.TempJob);

        float sum = 0f;

        IngredientData temp;

        for (int i = 0; i < source.Length; i++)
        {
            temp = source[i];
            merge.Add(temp.identify.name, temp.volume.value);
        }

        for (int i = 0; i < target.Length; i++)
        {
            temp = source.list[i];
            if (merge.ContainsKey(temp.identify.name))
            {
                merge[temp.identify.name] -= temp.volume.value;
            } else
            {
                merge.Add(temp.identify.name, temp.volume.value);
            }
           
        }

        foreach (var pair in merge)
        {
            sum += Mathf.Pow(pair.Value, 2);
        }

        merge.Dispose();

        return Mathf.Sqrt(sum);
    }



    public int CountFromTwoList(in NativeList<IngredientData> source, in NativeList<IngredientData> target)
    {
        // Ước lượng dung lượng ban đầu = tổng chiều dài
        NativeParallelHashSet<IngredientIdentifyData> set = new NativeParallelHashSet<IngredientIdentifyData>(source.Length + target.Length, Allocator.TempJob);

        for (int i = 0; i < source.Length; i++)
            set.Add(source[i].identify);

        for (int i = 0; i < target.Length; i++)
            set.Add(target[i].identify);

        int count = set.Count();
        set.Dispose();
        return count;
    }



}

public struct IngredientVolumeDesc : IComparer<IngredientData>
{
    public readonly int Compare(IngredientData x, IngredientData y)
    {
        return y.volume.CompareTo(x.volume);
    }
}
