using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class HandJointLimiter : MonoBehaviour
{
    [Header("Giới hạn Local Rotation (Euler)")]

    public bool lockX = true;
    public float minX = -70f;
    public float maxX = 45f;


    public bool lockY = true;
    public float minY = -5f;
    public float maxY = 100f;

    public bool lockZ = true;
    public float minZ = -30f;
    public float maxZ = 30f;

    private void Awake()
    {
        minX = -70f;
        maxX = 45f;

        minY = -100f;
        maxY = 20f;

        minZ = -30f;
        maxZ = 30f;
    }

    void LateUpdate()
    {
        Vector3 localEuler = transform.localEulerAngles;
        localEuler = NormalizeEuler(localEuler);

        if (lockX) localEuler.x = 0;
        else localEuler.x = Mathf.Clamp(localEuler.x, minX, maxX);

        if (lockY) localEuler.y = 0f;
        else localEuler.y = Mathf.Clamp(localEuler.y, minY, maxY);


        if (lockZ) localEuler.z = 0f;
        else localEuler.z = Mathf.Clamp(localEuler.z, minZ, maxZ);

        transform.localEulerAngles = localEuler;
    }

    Vector3 NormalizeEuler(Vector3 euler)
    {
        euler.x = Mathf.Repeat(euler.x + 180f, 360f) - 180f;
        euler.y = Mathf.Repeat(euler.y + 180f, 360f) - 180f;
        euler.z = Mathf.Repeat(euler.z + 180f, 360f) - 180f;
        return euler;
    }
}

[Serializable]
public struct ValueLimiter
{
    public float min;
    public float max;
    public float value;

    public bool isLock;

    public float LimitValue() => Mathf.Clamp(value, min, max);
}