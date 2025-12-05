using KBCore.Refs;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;

public class Vegetable : Ingredient,
    IInteractable
{
    [SerializeField] VegetableDataSO _baseData;

    #region References

    [SerializeField, HideInInspector] PickableSystem _pickableComponent;

    [SerializeField, HideInInspector] VegetableInteractSystem _interactSystem;

    [SerializeField, HideInInspector] VegetableVFXSystem _visualSystem;
    private void Awake()
    {
        AddSystem();

        LoadSO();


    }
    #endregion
    protected override void AddSystem()
    {
        base.AddSystem();

        _pickableComponent = gameObject.GetOrAddComponent<VegetablePickableSystem>();

        _interactSystem = gameObject.GetOrAddComponent<VegetableInteractSystem>();

        _visualSystem = gameObject.GetOrAddComponent<VegetableVFXSystem>();

    }

    public override InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData("Use Pot to Interact") /*new InteractUIData("Pick up")*/;

        if (gameObject.TryGetComponent(out IInteractor<Vegetable> vegetableInteractor)) return vegetableInteractor.OnAcceptUI(this);

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor)) return ingredientInteractor.OnAcceptUI(this);

        return new InteractUIData("Use Pot to interact");
    }

    protected override void LoadSO()
    {


        if (_baseData == null) return;


        _baseData.TryGetValue(out _identify);

        if (_baseData.TryGetValue(out VolumeData volume))
        {
            _flavorSystem.TrySetValue(volume);
        }

        if (_baseData.TryGetValue(out FlavorData flavor))
        {
            _flavorSystem.TrySetValue(flavor);
            flavor.Dispose();
        }

        if (_baseData.TryGetValue(out IngredientCookableData cookable))
        {
            _cookableSystem.TrySetValue(cookable);
        }

    }

    public override InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null)
            return InteractAction.Default;

        if (gameObject.TryGetComponent(out IInteractor<Vegetable> vegetableInteractor)) return vegetableInteractor.OnAccept(this);

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor)) return ingredientInteractor.OnAccept(this);

        return InteractAction.Default;
    }

    public override void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<Vegetable> liquidInteractor))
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

/*public class VegetableInit : MonoBehaviour
{
    [SerializeField] VegetableDataSO _baseData;

    [SerializeField, HideInInspector] PickableSystem _pickableComponent;

    [SerializeField, HideInInspector] VegetableInteractSystem _interactSystem;

    [SerializeField, HideInInspector] VegetableVFXSystem _visualSystem;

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
    }
}*/