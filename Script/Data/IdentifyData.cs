using System;
using Unity.Collections;


public struct IdentifyData : IEquatable<IdentifyData>
{
    public readonly int id;

    public FixedString128Bytes name;

    public IdentifyData(IdentifyData clone)
    {
        id = clone.id;
        name = clone.name;
    }

    public IdentifyData(int id, string name)
    {
        this.id = id;
        this.name = new FixedString128Bytes(name);
    }


    public bool Equals(IdentifyData other)
    {
        return id == other.id && name.Trim().Equals(other.name.Trim());
    }


    public readonly override int GetHashCode()
    {
        return HashCode.Combine(id, name);
    }
}

