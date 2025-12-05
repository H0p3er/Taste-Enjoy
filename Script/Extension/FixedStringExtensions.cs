using Unity.Burst;
using Unity.Collections;

[BurstCompile]
public static class FixedStringExtensions
{
    public static FixedString64Bytes SafeTrim(this FixedString64Bytes str)
    {
        int start = 0;
        int end = str.Length - 1;

        // Loại bỏ khoảng trắng đầu
        while (start <= end && str[start] == ' ')
            start++;

        // Loại bỏ khoảng trắng cuối
        while (end >= start && str[end] == ' ')
            end--;

        FixedString64Bytes trimmed = default;

        for (int i = start; i <= end; i++)
            trimmed.Append(str[i]);

        return trimmed;
    }


    public static FixedString128Bytes SafeTrim(this FixedString128Bytes str)
    {
        int start = 0;
        int end = str.Length - 1;

        // Loại bỏ khoảng trắng đầu
        while (start <= end && str[start] == ' ')
            start++;

        // Loại bỏ khoảng trắng cuối
        while (end >= start && str[end] == ' ')
            end--;

        FixedString128Bytes trimmed = default;

        for (int i = start; i <= end; i++)
            trimmed.Append(str[i]);

        return trimmed;
    }
}
