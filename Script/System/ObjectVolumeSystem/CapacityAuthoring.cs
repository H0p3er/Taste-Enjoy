using System;
using Unity.Entities;
using UnityEngine;

public class CapacityAuthoring : MonoBehaviour, IData<CapacityData>
{
    [SerializeField] float _value;

    public bool TryGetValue(out CapacityData data)
    {
        throw new NotImplementedException();
    }

    public void TrySetValue(in CapacityData data)
    {
        throw new NotImplementedException();
    }

    private class CapacityBaker : Baker<CapacityAuthoring>
    {
        public override void Bake(CapacityAuthoring authoring)
        {
            Entity entity = GetEntity(authoring, TransformUsageFlags.Dynamic);

            AddComponent(entity, new VolumeData { value = authoring._value });

        }
    }
}
