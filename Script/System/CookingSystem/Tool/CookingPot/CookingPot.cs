using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TasteEnjoy.CookingSystem.Tool
{
    
}


public partial class CookingPot : MonoBehaviour
{
    [Header("Base Attribute")]
    public string potName;
    [SerializeReference] CookingPotDataSO _baseData;

    [Header("System Properties")]
    [SerializeReference, HideInInspector] CookingPotPickableSystem _pickableSystem;
    [SerializeReference, HideInInspector] CookingPotInteractSystem _interactHandler;
    [SerializeReference, HideInInspector] CookingPotContainerSystem _containerSystem;
    [SerializeReference, HideInInspector] CookingPotCookableSystem _cookableSystem;

    private void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");

        _interactHandler = gameObject.GetOrAddComponent<CookingPotInteractSystem>();

        _interactHandler.enabled = true;

        _containerSystem = gameObject.GetOrAddComponent<CookingPotContainerSystem>();

        _pickableSystem = gameObject.GetOrAddComponent<CookingPotPickableSystem>();

        _cookableSystem = gameObject.GetOrAddComponent<CookingPotCookableSystem>();

        LoadSO();
    }

    protected void LoadSO()
    {
        if (_baseData == null) return;

        _baseData.TryGetValue(out CapacityData capacityData);

        _containerSystem.TrySetValue(capacityData);

        _baseData.TryGetValue(out PickableData pickableData);

        _pickableSystem.TrySetValue(pickableData);


    }
}

public partial class CookingPot : IData<CookingPotData>
{
    public bool TryGetValue(out CookingPotData data)
    {
        _containerSystem.TryGetValue(out IngredientListData ingredientListData);

        _pickableSystem.TryGetValue(out PickableData pickableData);

        _containerSystem.TryGetValue(out CapacityData capacityData);

        data = new(
            new IdentifyData(gameObject.GetInstanceID(), potName),
            capacityData,
            ingredientListData,
            pickableData,
            Allocator.Temp
        );

        ingredientListData.Dispose();

        return true;
    }

    public void TrySetValue(in CookingPotData data)
    {
        _containerSystem.TrySetValue(data.ingredients);
    }
}

public partial class CookingPot : IInteractable
{
    #region IInteractable Implementation
    public GameObject Instance => gameObject;


    public InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData("Pick up pot");

        if (gameObject.TryGetComponent(out IInteractor<CookingPot> interactor)) interactor.OnAcceptUI(this);

        return new InteractUIData();
    }

    public InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null) return InteractAction.Pickup;

        if (gameObject.TryGetComponent(out IInteractor<CookingPot> interactor))
            return interactor.OnAccept(this);

        return InteractAction.Default;
    }


    public void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<CookingPot> interactor)) interactor.Interact(this);
    }
    #endregion
}

public enum LiquidLevel
{
    None = 0,
    Low = 1,
    Middle = 2,
    High = 3,
}