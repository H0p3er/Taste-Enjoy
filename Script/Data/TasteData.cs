
using System;
using Unity.Collections;
using UnityEngine;


public struct TasteData : 
    IAdditive<TasteData, TasteData>,
    IMultiplicative<float,TasteData>, 
    IComparable<TasteData>, 
    IEquatable<TasteData>
{
    const float MAX_TASTE = 1f;

    const float MIN_TASTE = 0f;

    public FixedString128Bytes tasteName;

    [Range(MIN_TASTE, MAX_TASTE)] public float value;

    public TasteData(string tasteName)
    {
        this.tasteName = tasteName;
        this.value = 0;
    }

    public TasteData(in TasteData taste)
    {
        this.tasteName = taste.tasteName;
        this.value = taste.value;
    }

    public TasteData(string tasteName, float value)
    {
        this.tasteName = tasteName;
        this.value = value;
    }

    public readonly TasteData Add(TasteData target)
    {
        TasteData taste = new();
        if (this.Equals(target))
        {
            taste.value = Mathf.Min(this.value + target.value, MAX_TASTE);       
            taste.tasteName = tasteName;
        } else
        {
            Debug.Log("Not same Taste");
        }

        return taste;
    }

    public readonly TasteData Subtract(TasteData target)
    {

        TasteData taste = new();
        if (this.Equals(target))
        {
            taste.value = Mathf.Max(this.value - target.value, MIN_TASTE);
            taste.tasteName = tasteName;
        }

        return taste;
    }

    public TasteData Multiply(float target)
    {
        value *= target;
        value = Mathf.Max(value, MIN_TASTE);
        value = Mathf.Min(value, MAX_TASTE);
        return this;
    }

    public TasteData Divide(float target)
    {

        try
        {
            value /= target;
            value = Mathf.Max(value, MIN_TASTE);
            value = Mathf.Min(value, MAX_TASTE);
            return this;
        }
        catch (DivideByZeroException e)
        {
            Debug.Log(e.Message);
            return new TasteData(this);
        }
    }

    public static TasteData operator +(TasteData source, TasteData target) => source.Add(target);
    public static TasteData operator -(TasteData source, TasteData target) => source.Subtract(target);
    public static TasteData operator *(TasteData source, float target) => source.Multiply(target);
    public static TasteData operator /(TasteData source, float target) => source.Divide(target);

    public override readonly int GetHashCode() => HashCode.Combine(tasteName);

    public readonly override string ToString()
    {
        return "Taste:{Name:"+tasteName+"; Value:"+value+"}";
    }

    public readonly bool Equals(TasteData other)
    {
        return tasteName.SafeTrim().Equals(other.tasteName.SafeTrim());
    }

    public readonly int CompareTo(TasteData other)
    {
        if (this.Equals(other) && this.value > other.value) return 1;

        if (this.Equals(other)) return 0;

        return -1;
    }
}

