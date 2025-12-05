using UnityEngine;
using UnityEngine.Events;

public class IngredientCookableSystem : MonoBehaviour,
    ICookable,
    IListElement<CookingPot>,
    IData<IngredientCookableData>
{
    public event UnityAction<CookingPotCookableData> IsCooking = delegate { };

    [SerializeField] IngredientCookableView _cookableData;

    [SerializeField] CookingPot _cookingPot;

    [SerializeField, HideInInspector] IngredientFlavorSystem _flavorSystem;

    /*    [SerializeField] public DishDecoration decoration;

    [SerializeField] public Smell smell;*/

    private void Awake()
    {
        _cookableData = new ();
        _flavorSystem = gameObject.GetOrAddComponent<IngredientFlavorSystem>();

    }

    public void OnCook(Fire fireLevel) {

        IsCooking.Invoke(new(fireLevel));
    } 

    public bool TryGetValue(out IngredientCookableData data)
    {    
        return _cookableData.TryGetValue(out data);
    }

    public void TrySetValue(in IngredientCookableData data)
    {
        _cookableData.TrySetValue(data);
    }

    public void OnCooked()
    {
        throw new System.NotImplementedException();
    }

    public void OnCooking()
    {
        throw new System.NotImplementedException();
    }

    public CookingPot Parent { get => _cookingPot; set => _cookingPot = value; }
}


