using System;
using UnityEngine;


public readonly struct CapacityData
{
    [Range(100, 10000)] public readonly float value;

    public CapacityData(float volumeCapacity)
    {
        value = volumeCapacity; 
    
    }
/*    public VolumeContainerData(float volumeCapacity, float currentVolume)
    {
        _volumeCapacity = volumeCapacity;
    }*/

}
