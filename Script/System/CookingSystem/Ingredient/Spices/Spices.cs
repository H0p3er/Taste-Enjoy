using UnityEngine;

public class Spices : Ingredient
{
    [SerializeField] SpicesDataSO _baseData;

    private void Awake()
    {
        AddSystem();

        LoadSO();
    }

    protected override void LoadSO()
    {
        if (_baseData == null) return;

        if (_baseData.TryGetValue(out VolumeData volume))
        {
            _flavorSystem.TrySetValue(volume);
        }

        if (_baseData.TryGetValue(out FlavorData flavor))
        {
            _flavorSystem.TrySetValue(flavor);
        }

        _baseData.TryGetValue(out _identify);

        if (_baseData.TryGetValue(out IngredientCookableData cookable))
        {
            _cookableSystem.TrySetValue(cookable);
        }

        flavor.Dispose();

    }

    public override InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData("Use Pot to Interact") /*return new InteractUIData("Pick up")*/;

        if (gameObject.TryGetComponent(out IInteractor<Spices> spicesInteractor)) return spicesInteractor.OnAcceptUI(this);

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor)) return ingredientInteractor.OnAcceptUI(this);

        return new InteractUIData();
    }

    public override InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null)
            return InteractAction.Default;

        if (gameObject.TryGetComponent(out IInteractor<Spices> vegetableInteractor)) return vegetableInteractor.OnAccept(this);

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor)) return ingredientInteractor.OnAccept(this);

        return InteractAction.Default;
    }

    public override void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<Spices> liquidInteractor))
        {
            liquidInteractor.Interact(this);
            return;
        }

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor))
        {
            ingredientInteractor.Interact(this);
            return;
        }
    }


}
