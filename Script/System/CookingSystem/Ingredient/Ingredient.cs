using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

public abstract partial class Ingredient : MonoBehaviour
{
    [Header("Base Attribute")]
    [SerializeField] protected IngredientIdentifyData _identify;
    [Header("System Properties")]
    [SerializeReference, HideInInspector] protected IngredientFlavorSystem _flavorSystem;
    [SerializeReference, HideInInspector] protected IngredientCookableSystem _cookableSystem;
   
    protected virtual void LoadSO() { }
    protected virtual void AddSystem()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");

        _cookableSystem = gameObject.GetOrAddComponent<IngredientCookableSystem>();

        _flavorSystem = gameObject.GetOrAddComponent<IngredientFlavorSystem>();
    }
    
    public GameObject Instance => gameObject;
}

public abstract partial class Ingredient : IInteractable
{
    public virtual InteractAction Accept(GameObject gameObject)
    {
        return InteractAction.Default;
    }

    public virtual InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData();

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> interactor)) return interactor.OnAcceptUI(this);
        
        return new InteractUIData();
    }

    public virtual void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> interactor)) interactor.Interact(this);
    }
}

public abstract partial class Ingredient :
    IData<IngredientData>
{
    public event UnityAction<IngredientData> OnChange = delegate { };
    public bool TryGetValue(out IngredientData data)
    {
        _cookableSystem.TryGetValue(out IngredientCookableData cookableData);

        _flavorSystem.TryGetValue(out FlavorData flavor);

        _flavorSystem.TryGetValue(out VolumeData volume);

        data = new IngredientData(
            _identify,
            flavor,
            volume,
            cookableData,
            Allocator.TempJob
        );

        flavor.Dispose();
        return true;
    }

    public void TrySetValue(in IngredientData data)
    {
        _flavorSystem.TrySetValue(data.flavor);
        _flavorSystem.TrySetValue(data.volume);
        _cookableSystem.TrySetValue(data.cookableData);
    }
}