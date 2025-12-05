using System;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;

public class EnumConvert<A, T> where A : Enum
{
    protected Dictionary<A, T> _dictionary;

    public EnumConvert()
    {
        _dictionary = new Dictionary<A, T>();
    }

    public void Register(A key, T value)
    {
        _dictionary[key] = value;
    }

    public bool TryGetValue(A key, out T value)
    {
        return _dictionary.TryGetValue(key, out value);
    }

    public T Get(A key)
    {
        if (!_dictionary.TryGetValue(key, out var value))
            throw new KeyNotFoundException($"Enum value {key} not registered.");
        return value;
    }

   
    public bool Contains(A key) => _dictionary.ContainsKey(key);
}

public interface IGamedataConvertibale<out A>
{
    public A ConvertTo();
}