
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
public struct FlavorData :
    IAdditive<TasteData, FlavorData>,
    IMultiplicative<float, FlavorData>,
    INativeListData<TasteData>
{

    public Allocator allocator;

    public NativeList<TasteData> taste;

    public FlavorData(Allocator allocator)
    {
        this.taste = new(allocator);
        this.allocator = allocator;
    }

    public FlavorData(in List<TasteView> flavor, Allocator allocator)
    {
        this.allocator = allocator;
        this.taste = new(flavor.Count, allocator);
        for (int i = 0; i < flavor.Count; i++)
        {
            if (flavor[i].TryGetValue(out TasteData taste)) this.taste.Add(taste);
        }
    }


    public FlavorData(in NativeList<TasteData> taste, Allocator allocator)
    {
        this.allocator = allocator;
        this.taste = new(taste.Capacity, allocator);
        this.taste.CopyFrom(taste);
    }


    public FlavorData(in FlavorData flavor, Allocator allocator)
    {
        this.allocator = allocator;
        taste = new(flavor.taste.Capacity, allocator);
        taste.CopyFrom(flavor.taste);
    }


    /*
        public float TotalValue() => _taste.Aggregate((a, b) => a.Add(b))._value;
    */
    /*    public float TasteValue() => FlavorSystem._instance.CaculateTaste(this);*/




    /*    private FlavorData NormalizeFlavor()
        {
            FlavorData flavor = this;
            if (TotalValue() == 0) return flavor;
            return flavor /= this.TotalValue();
        }
    */


    public FlavorData Add(TasteData target) {

        if (taste.Contains(target))
        {
            int index = taste.SafeFindIndex(target);
            taste[index] += target;

        } else
        {
            taste.Add(target);
        }

        FlavorData result = new(taste, allocator);
        return result;
    } 

    public FlavorData Subtract(TasteData target) {
        if (taste.Contains(target))
        {
            int index = taste.SafeFindIndex(target);

            if (taste[index].value > target.value) taste[index] -= target;

            else taste.RemoveAt(index);
        }

        FlavorData result = new(taste, allocator);
        return result;
    }

    public FlavorData Multiply(float target)
    {
        for (int i = 0; i < taste.Length; i ++)
        {
            taste[i] *= target;
        }

        FlavorData result = new(taste, allocator);
        return result;
    }

    public FlavorData Divide(float target)
    {
        try
        {
            for (int i = 0; i < taste.Length; i++)
            {
                taste[i] /= target;
            }
            FlavorData result = new(taste, allocator);
            return result;

        }
        catch (DivideByZeroException e)
        {
            Debug.Log(e.Message);
            return new FlavorData();
        }
    }


    public readonly override string ToString()
    {
        if (taste.IsEmpty) return "Taste is empty";

        if (taste.Length == 0) return "There is no taste";

        StringBuilder stringBuilder = new ();

        stringBuilder.Append("List of Taste:");

        foreach (var item in taste) { 
            stringBuilder.Append("\n" +item.ToString());
        }

        return stringBuilder.ToString();
    }

    public void Dispose()
    {
        if (taste.IsCreated) {
            taste.Dispose();

            taste = default;
        }
    }

    public readonly bool IsCreated => taste.IsCreated;

    public readonly bool IsEmpty => taste.IsEmpty;
    /*
   public FlavorData Normalize => NormalizeFlavor();*/
    public readonly int Length => taste.Length;

    public readonly List<TasteData> ToList => new (taste);

    public TasteData this[int index] { get => taste.ElementAt(index); set => taste.ElementAt(index) = value; }


    /*  public static FlavorData operator +(FlavorData source, FlavorData target) => source.Merge(target);*/

    public static FlavorData operator *(FlavorData source, float value) => source.Multiply(value);

    public static FlavorData operator /(FlavorData source, float value) => source.Divide(value);

    public static FlavorData operator +(FlavorData source, TasteData target) {
        FlavorData result = source.Add(target);

        source.Dispose();

        return result;
    }

    public static FlavorData operator -(FlavorData source, TasteData target) {

        FlavorData result = source.Subtract(target);

        source.Dispose();

        return result;
    } 


}

public struct FlavorUtil
{

    public static FlavorData Merge(
        FlavorData source,
        FlavorData target,
        VolumeData sourceVolume,
        VolumeData targetVolume,
        Allocator allocator)
    {
        float totalVolume = (sourceVolume + targetVolume).value;

/*        Debug.Log("Total Volume:" + totalVolume);*/

        var sourceFlavor = new Dictionary<string, float>(source.Length);
        var targetFlavor = new Dictionary<string, float>(target.Length);

        foreach (var a in source.taste) {
            sourceFlavor.Add(a.tasteName.ToString(), a.value);
        }
        foreach (var a in target.taste) {
            targetFlavor.Add(a.tasteName.ToString(), a.value);
        }
   

        var allNames = new HashSet<string>(sourceFlavor.Keys);
        allNames.UnionWith(targetFlavor.Keys);

        FlavorData result = new(allocator);

        foreach (var name in allNames)
        {
            float val1 = sourceFlavor.TryGetValue(name, out var v1) ? v1 * sourceVolume.value : 0f;
            float val2 = targetFlavor.TryGetValue(name, out var v2) ? v2 * targetVolume.value : 0f;
            float sum = (val1 + val2) / totalVolume;

            result += new TasteData(name, sum);
        }

/*        Debug.Log("Merge Flavor:\n" + result.ToString());*/

        return result;
    }

    private static float GetDivideVolume(VolumeData sourceVolume, VolumeData targetVolume)
    {

        if (sourceVolume.IsZero && targetVolume.IsZero) return 1f;

        if (sourceVolume.IsZero) return targetVolume.value;

        if (targetVolume.IsZero) return sourceVolume.value;

        return (sourceVolume + targetVolume).value;
    }
}