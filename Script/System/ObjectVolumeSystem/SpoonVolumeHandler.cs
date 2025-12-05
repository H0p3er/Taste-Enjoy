using UnityEngine;

public class SpoonVolumeHandler : MonoBehaviour
{
    [SerializeField] float _volume;

    [SerializeField] IngredientListData _ingredients;

    public float Capacity { get => _volume; set => _volume = Capacity; }

    public void Add(float target)
    {
        _volume += target;
    }

/*    public bool Equals(IContainerData other) => _volume == other.Capacity;*/

    public void Subtract(float target)
    {
        _volume -= target;
    }

    [SerializeField] public float volumeDecreaseValue;
}
