using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FingerJointLimiter : MonoBehaviour
{
    [Header("Giới hạn Local Rotation (Euler)")]
    public float minX = -20f;
    public float maxX = 70f;

    public bool lockY = true;
    public bool lockZ = true;

    private void Awake()
    {
        minX = -20f;
        maxX = 70f;
    }

    void LateUpdate()
    {
        Vector3 localEuler = transform.localEulerAngles;
        localEuler = NormalizeEuler(localEuler);

        localEuler.x = Mathf.Clamp(localEuler.x, minX, maxX);

        if (lockY) localEuler.y = 0f;
        if (lockZ) localEuler.z = 0f;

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
