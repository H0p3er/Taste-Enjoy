using System.Collections.Generic;

public static class ListExtensions
{
    public static bool ContainIndex<T>(this List<T> list, int index)
    {
        if (index < 0 || index >= list.Count) return false;

        return true;
    }
}