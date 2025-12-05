using System;
using Unity.Burst;
using Unity.Collections;

[BurstCompile]
public static class NativeArrayExtensions
{
    /// <summary>
    /// Kiểm tra xem NativeArray có chứa phần tử "value" không.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool Contains<T>(this NativeArray<T> array, T value)
        where T : unmanaged, IEquatable<T>
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i].Equals(value))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Tìm vị trí đầu tiên của phần tử nhất định.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <param name="value"></param>
    /// <returns>Trả về -1 nếu không tìm thấy</returns>
    public static int FindIndex<T>(this NativeArray<T> array, T value)
        where T : unmanaged, IEquatable<T>
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i].Equals(value))
                return i;
        }
        return -1;

    }

}


[BurstCompile]
public static class NativeListExtensions
{
    /// <summary>
    /// Kiểm tra xem NativeList có chứa phần tử "value" không.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static bool SafeContains<T>(this NativeList<T> array, T value)
        where T : unmanaged, IEquatable<T>
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i].Equals(value))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Tìm vị trí đầu tiên của phần tử nhất định.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <param name="value"></param>
    /// <returns>Trả về -1 nếu không tìm thấy</returns>
    public static int SafeFindIndex<T>(this NativeList<T> array, T value)
        where T : unmanaged, IEquatable<T>
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i].Equals(value))
                return i;
        }
        return -1;
    }


    public static void SafeRemoveByIndexList<T>(this NativeList<T> array, in NativeList<int> removeIndex)
        where T : unmanaged, IEquatable<T>
    {
        if (!removeIndex.IsCreated) return;
              
        removeIndex.Sort();

        for (int i = removeIndex.Length - 1; i >= 0; i--)
        {
            array.RemoveAt(removeIndex[i]);
        }

    }
}