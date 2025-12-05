using UnityEngine;

public class IngredientFlavorSystem : MonoBehaviour, IEatable, IData<VolumeData>
{
    [SerializeField] Ingredient _ingredient;

    [SerializeField] FlavorView _flavorData;

    [SerializeField] VolumeView _volumeData;

    public bool IsEatable => true;

    public string Name => string.Empty;

    private void Awake()
    {
        _flavorData = new FlavorView();

        _volumeData = new VolumeView();

        _ingredient = gameObject.GetOrAddComponent<Ingredient>();
    }


    public void OnEat()
    {
        
    }

    public bool TryGetValue(out FlavorData data)
    {
        return _flavorData.TryGetValue(out data);
    }

    public void TrySetValue(in FlavorData data)
    {
        _flavorData.TrySetValue(data);
    }

    public bool TryGetValue(out VolumeData data)
    {
        _volumeData.TryGetValue(out data);
        return data != null;
    }

    public void TrySetValue(in VolumeData data)
    {
        _volumeData.TrySetValue(data);
    }
}
