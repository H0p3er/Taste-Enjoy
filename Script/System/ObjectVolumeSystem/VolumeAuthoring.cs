using Unity.Entities;
using UnityEngine;
using UnityEngine.Events;
public class VolumeAuthoring : MonoBehaviour, IData<VolumeData> {
    public event UnityAction<VolumeData> Update = delegate {};

    [SerializeField] MeshRenderer meshRenderer;

    [SerializeField] float _value;

    private void FixedUpdate()
    {
        if (_value <= 0) {
            meshRenderer.enabled = false;
        }
    }

    public bool TryGetValue(out VolumeData data)
    {

        data = new VolumeData(_value);
        return true;
    }

    public void TrySetValue(in VolumeData data)
    {
        _value = data.value;
    }

    private class VolumneBaker : Baker<VolumeAuthoring>
    {
        public override void Bake(VolumeAuthoring authoring)
        {
            Entity entity = GetEntity(authoring, TransformUsageFlags.Dynamic);

            AddComponent(entity, new VolumeData { value = authoring._value});

        }
    }
}
