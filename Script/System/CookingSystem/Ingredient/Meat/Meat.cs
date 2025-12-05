using UnityEngine;
using static UnityEngine.InputSystem.OnScreen.OnScreenStick;

public class Meat : Ingredient, IInteractable
{

    [SerializeField] MeatDataSO _baseData;

    [SerializeField, HideInInspector] MeatInteractHandler _interactHandler;

    private void Awake()
    {
        AddSystem();
    }

    protected override void AddSystem()
    {
        base.AddSystem();

        _interactHandler = gameObject.GetOrAddComponent<MeatInteractHandler>();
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


    public override InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData("Use Pot to Interact") /*new InteractUIData("Pick up")*/;

        if (gameObject.TryGetComponent(out IInteractor<Meat> vegetableInteractor)) return vegetableInteractor.OnAcceptUI(this);

        if (gameObject.TryGetComponent(out IInteractor<Ingredient> ingredientInteractor)) return ingredientInteractor.OnAcceptUI(this);

        return new InteractUIData("Use Pot to interact");
    }



    public override InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null) return InteractAction.Default;

        if (gameObject.TryGetComponent(out IInteractor<Meat> interactor)) return interactor.OnAccept(this);

        return InteractAction.Default;
    }

    public override void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject.TryGetComponent(out IInteractor<Meat> interactor)) interactor.Interact(this);
    }

    /*    public override IngredientData GetData()
        {
            IngredientData ingredientData = base.GetData();

            ingredientData.ingredientCookingTime = _cookingTimeHandler.Value;
            ingredientData.isCooked = _cookingTimeHandler.IsCooked;

            return ingredientData;
        }*/
}

public class MeatInteractHandler : MonoBehaviour, IInteractor<CookingPot>
{
    public GameObject Instance => gameObject;

    /// <summary>
    /// Drop To Cooking Pot
    /// </summary>
    /// <param name="interactable"></param>
    /// <returns></returns>
    public InteractAction OnAccept(CookingPot interactable)
    {
        Debug.Log(this.name + " add to" + interactable.name);

        /*     cookingPot.AddIngredient(this);*/
        return InteractAction.Drop;
    }

    public void Interact(CookingPot interactable)
    {
        transform.SetParent(interactable.transform);
        transform.localPosition = Vector3.zero + (float)1 * Vector3.up;
        transform.rotation = Quaternion.Euler(Vector3.zero);
    }

    public InteractUIData OnAcceptUI(CookingPot interactable)
    {
        return  new InteractUIData("Bỏ vào nồi");
    }
}