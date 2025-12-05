using System;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine.UIElements;


public interface IData<T> : IReadonlyData<T>
{
    public void TrySetValue(in T data);
}


public interface IReadonlyData<T>
{
    public bool TryGetValue(out T data);
}

public interface IEntity
{
    public T GetMediator<T>() where T : IMediator;
}


public interface IMediator
{
    public T Get<T>() ;
}

public interface INativeData : IDisposable
{
    public bool IsCreated { get; }
}


public interface INativeListData<T> : INativeData
{
    public int Length { get; }

    public bool IsEmpty { get; }

    T this[int index] { get; set; }

}

public interface IListElement<T> where T : class
{
    public T Parent { get; set; }

    public void Realease() => Parent = null;
}
