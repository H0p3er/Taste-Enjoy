using System;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;


public struct VolumeData : 
    IOperatable<VolumeData,VolumeData>,
    IMultiplicative<float, VolumeData>,
    IComparable<VolumeData>,
    IComponentData,
    IEquatable<VolumeData>
{
    [SerializeField] public float value;

    public VolumeData(float value)
    {
        this.value = value;
    }

    public VolumeData(VolumeData volume)
    {
        this.value = volume.value;
    }

    public void Subtract(float target)
    {
        throw new NotImplementedException();
    }

    public readonly VolumeData Add(VolumeData target)
    {
        return new(value + target.value); 
    }

    public readonly VolumeData Subtract(VolumeData target)
    {
        return new(value - target.value);
    }

    public readonly VolumeData Multiply(VolumeData target)
    {
        return new(value * target.value);
    }

    public readonly VolumeData Divide(VolumeData target)
    {
        return new(value / target.value);
    }


    public readonly VolumeData Multiply(float target)
    {
        return new (value * target);
    }

    public readonly VolumeData Divide(float target)
    {
        return new(value / target);
    }

    public readonly int CompareTo(VolumeData other)
    {
        if (value == other.value) return 0;

        if (value > other.value) return 1;

        return -1;

    }

    public override bool Equals(object obj)
    {
        return obj is VolumeData data &&
               value == data.value;
    }

    public readonly bool Equals(VolumeData other)
    {
        return value == other.value;
    }

    public readonly override int GetHashCode()
    {
        return HashCode.Combine(value, value);
    }


    public readonly bool IsZero => value == 0;

    public static VolumeData operator +(VolumeData source, VolumeData target) => source.Add(target);

    public static VolumeData operator -(VolumeData source, VolumeData target) => source.Subtract(target);

    public static VolumeData operator *(VolumeData source, VolumeData target) => source.Multiply(target);

    public static VolumeData operator /(VolumeData source, VolumeData target) => source.Divide(target);

    public static VolumeData operator *(VolumeData source, float target) => source.Multiply(target);

    public static VolumeData operator /(VolumeData source, float target) => source.Divide(target);

    public static bool operator >(VolumeData source, VolumeData target) => source.CompareTo(target) == 1;

    public static bool operator ==(VolumeData source, VolumeData target) => source.CompareTo(target) == 0;

    public static bool operator !=(VolumeData source, VolumeData target) => source.CompareTo(target) != 0;

    public static bool operator <(VolumeData source, VolumeData target) => source.CompareTo(target) == -1;
}