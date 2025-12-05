using UnityEngine;

public class VegetablePickableSystem : PickableSystem
{
    [SerializeField, HideInInspector] VegetableVFXSystem _visualSystem;

    private void Awake()
    {
        _visualSystem = gameObject.GetOrAddComponent<VegetableVFXSystem>();
        _collider = gameObject.GetOrAddComponent<Collider>();
    }

    public override void OnPickup()
    {
        base.OnPickup();
        _visualSystem.OnVisiable(false);
    }

    public override void Place(IPlaceable placeable) 
    {
/*        Debug.Log("Place");*/
        base.Place(placeable);

        if (placeable.Instance.TryGetComponent(out CookingPot cookingPot)) {
            _visualSystem.OnVisiable(false);
        } 
        else _visualSystem.OnVisiable(true);
    }
}