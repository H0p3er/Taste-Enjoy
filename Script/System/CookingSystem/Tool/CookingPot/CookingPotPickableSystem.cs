using UnityEngine;

public class CookingPotPickableSystem : PickableSystem
{
    [SerializeReference] CookingPot _cookingPot;

    [SerializeReference] CookingPotCookableSystem _cookableSystem;

    [SerializeReference] ContainerVFXSystem _containerVFXSystem;

    private void Awake()
    {
        _cookingPot = gameObject.GetOrAddComponent<CookingPot>();

        _cookableSystem = gameObject.GetOrAddComponent<CookingPotCookableSystem>();
        
        _containerVFXSystem = gameObject.GetOrAddComponent<ContainerVFXSystem>();

        _collider = gameObject.GetOrAddComponent<Collider>();

    }

    public override void OnPickup()
    {
        base.OnPickup();
        _cookableSystem.SetGasPosition(null);
        _containerVFXSystem.OnVisiable(false);
    }

    public override void Place(IPlaceable placeable)
    {
        base.Place(placeable);

        _containerVFXSystem.OnVisiable(true);

        if (placeable == null) return;

        if (placeable.Instance.TryGetComponent(out GasPosition gasPosition)) _cookableSystem.SetGasPosition(gasPosition);
    }
}