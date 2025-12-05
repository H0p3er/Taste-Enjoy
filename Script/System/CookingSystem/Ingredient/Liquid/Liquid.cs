using System.Collections;
using UnityEngine;

public class Liquid : Ingredient
{
    #region Referance   

    [SerializeField] LiquidDataSO _baseData;

    [SerializeField, HideInInspector] LiquidInteractSystem _interactSystem;

    [SerializeField, HideInInspector] LiquidVFXSystem _vfxSystem;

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

    protected override void AddSystem()
    {
        base.AddSystem();

        _interactSystem = gameObject.GetOrAddComponent<LiquidInteractSystem>();
    }

    #endregion

    public override InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData("Use Pot to Interact");

        if (gameObject.TryGetComponent(out IInteractor<Liquid> interactor)) return interactor.OnAcceptUI(this);

        return new InteractUIData();
    }

    public override InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null) return InteractAction.Default;

        if (gameObject.TryGetComponent(out IInteractor<Liquid> liquidInteractor)) return liquidInteractor.OnAccept(this);

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor)) return ingredientInteractor.OnAccept(this);

        return InteractAction.Default;
    }

    public override void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<Liquid> liquidInteractor)) {
            liquidInteractor.Interact(this);
            return;
        }

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor)) {
            ingredientInteractor.Interact(this);
            return;
        } 
    }

}
