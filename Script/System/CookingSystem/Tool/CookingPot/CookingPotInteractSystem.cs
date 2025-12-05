using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public partial class CookingPotInteractSystem : MonoBehaviour
{
    [SerializeReference, HideInInspector] CookingPot _instance;
    [SerializeReference, HideInInspector] CookingPotPickableSystem _pickableSystem;
    [SerializeReference, HideInInspector] CookingPotCookableSystem _cookableSystem;
    [SerializeReference, HideInInspector] SFXSystem _soundSystem;
    [SerializeReference, HideInInspector] CookingPotContainerSystem _containerSystem;

    public GameObject Instance => gameObject;

    private void Awake()
    {
        if (TryGetComponent(out CookingPot instance)) _instance = instance;

        _pickableSystem = gameObject.GetOrAddComponent<CookingPotPickableSystem>();

        _soundSystem = gameObject.GetOrAddComponent<SFXSystem>();

        _containerSystem = gameObject.GetOrAddComponent<CookingPotContainerSystem>();

        _cookableSystem = gameObject.GetOrAddComponent<CookingPotCookableSystem>();
        
        _cookableSystem.enabled = false;
        
        gameObject.GetOrAddComponent<ContainerVFXSystem>();

        _cookableSystem.enabled = true;

        _soundSystem.enabled = true;


    }

    float GetRandomVolumeValue(IngredientData ingredient)
    {
        IngredientLevel level = (IngredientLevel) UnityEngine.Random.Range(0,3);

/*        ingredient.ingredientLevel
*/
        switch (level)
        {
            case IngredientLevel.High:
                return UnityEngine.Random.Range(0f, ingredient.volume.value / 5);

            case IngredientLevel.Middle:
                return UnityEngine.Random.Range(0f, ingredient.volume.value / 2);

            case IngredientLevel.Low:
                return UnityEngine.Random.Range(0f, ingredient.volume.value / 1);

            case IngredientLevel.None:
                return ingredient.volume.value;

            default:
                return 0f;
        }
    }
}


public partial class CookingPotInteractSystem : IInteractor<Trash>{

    public InteractAction OnAccept(Trash interactable)
    {
        return InteractAction.Trash;
    }

    public void Interact(Trash interactable)
    {
        Debug.Log("Trash");

        _containerSystem.Clear();
    }

    public InteractUIData OnAcceptUI(Trash interactable)
    {
        return new InteractUIData("Throw in trash");
    }
}


public partial class CookingPotInteractSystem : IInteractor<Dish>
{
    public InteractAction OnAccept(Dish interactable)
    {
        if (interactable == null) return InteractAction.Default;

        return InteractAction.PouringDish;
    }

    public void Interact(Dish interactable)
    {
        if (interactable == null) return;

        if (_cookableSystem.TryGetValue(out RecipeData recipeData))
        {
 /*           Debug.Log("Pour Dish");*/
            DishData dishData = new(recipeData, Allocator.Temp);

            interactable.TrySetValue(dishData);

            dishData.Dispose();

            recipeData.Dispose();

            _containerSystem.Clear();
        }

    }

    public InteractUIData OnAcceptUI(Dish interactable)
    {
        return new InteractUIData("Pour food into the bowl");
    }
}


public partial class CookingPotInteractSystem : IInteractor<CookingPot>
{

    public InteractUIData OnAcceptUI(CookingPot interactable)
    {
        return new InteractUIData("Pour into another pot");
    }

    /// <summary>
    /// Pouring
    /// </summary>
    /// <param name="interactable"></param>
    /// <returns></returns>
    public InteractAction OnAccept(CookingPot interactable)
    {
        if (interactable == null) return InteractAction.Default;

        return InteractAction.Pouring;
    }

    public void Interact(CookingPot interactable)
    {

        if (interactable == null) return;

        if (_instance.TryGetValue(out CookingPotData sourceTmp)
            && interactable.TryGetValue(out CookingPotData targetTmp))
        {
            Debug.Log("Pouring: " + this.name + " to " + interactable.name);
            Pour(ref sourceTmp.ingredients, ref targetTmp.ingredients);
            Debug.Log("Volume: " + sourceTmp.volume.value + " to " + targetTmp.volume.value);

            _instance.TrySetValue(sourceTmp);

            interactable.TrySetValue(targetTmp);

            sourceTmp.Dispose();

            targetTmp.Dispose();

        }

    }

    public void Pour(ref IngredientListData source, ref IngredientListData target)
    {
        IngredientListData temp = new(Allocator.Temp);

        if (source.list.IsEmpty)
        {
            temp.Dispose();
            return;
        }

        temp.CopyFrom(source.list, Allocator.Temp);

        for (int i = 0; i < temp.Length; i++)
        {
            Debug.Log("Mix" + source);

            IngredientData ingredient = temp.list[i];

            ingredient.volume = new(GetRandomVolumeValue(temp.list[i]));

            source -= ingredient;

            target += ingredient;
        }

        temp.Dispose();
    }

}


public partial class CookingPotInteractSystem : IInteractor<Vegetable>
{
    public InteractAction OnAccept(Vegetable interactable)
    {
        return InteractAction.GetWater;
    }

    public void Interact(Vegetable interactable)
    {
        _containerSystem.OnPlace(interactable);
    }

    public InteractUIData OnAcceptUI(Vegetable interactable)
    {
        interactable.TryGetValue(out IngredientData ingredientData);

        InteractUIData interactUI = new("Put " + ingredientData.volume.value + " mg/s " + ingredientData.identify.name.ToString() + " into the pot");

        ingredientData.Dispose();

        return interactUI;
    }
}


public partial class CookingPotInteractSystem : IInteractor<Spices>
{
    public InteractAction OnAccept(Spices interactable)
    {
        return InteractAction.GetWater;
    }

    public void Interact(Spices interactable)
    {
        _containerSystem.OnPlace(interactable);
    }

    public InteractUIData OnAcceptUI(Spices interactable)
    {
        interactable.TryGetValue(out IngredientData ingredientData);

        InteractUIData interactUI = new("Put " + ingredientData.volume.value + " mg/s " + ingredientData.identify.name.ToString() + " into the pot");

        ingredientData.Dispose();

        return interactUI;
    }
}


public partial class CookingPotInteractSystem : IInteractor<Liquid>
{
    public InteractAction OnAccept(Liquid interactable)
    {
        return InteractAction.GetWater;
    }

    public void Interact(Liquid interactable)
    {
        _containerSystem.OnPlace(interactable);
    }

    public InteractUIData OnAcceptUI(Liquid interactable)
    {
        interactable.TryGetValue(out IngredientData ingredientData);

        InteractUIData interactUI = new("Pour "+ ingredientData.volume.value +" ml/s " + ingredientData.identify.name.ToString() + " into the pot");

        ingredientData.Dispose();

        return interactUI;
    }
}

public partial class CookingPotInteractSystem : IInteractor<Meat>
{
    public InteractAction OnAccept(Meat interactable)
    {
        return InteractAction.GetWater;
    }

    public void Interact(Meat interactable)
    {
        _containerSystem.OnPlace(interactable);
    }

    public InteractUIData OnAcceptUI(Meat interactable)
    {
        interactable.TryGetValue(out IngredientData ingredientData);

        InteractUIData interactUI = new("Put " + ingredientData.volume.value + " mg/s " + ingredientData.identify.name.ToString() + " into the pot");

        ingredientData.Dispose();

        return interactUI;
    }
}



public partial class CookingPotInteractSystem : IInteractor<GasPosition>
{
    public InteractAction OnAccept(GasPosition interactable)
    {
        if (interactable == null) return InteractAction.Default;

        return InteractAction.Place;
    }

    public void Interact(GasPosition interactable)
    {
        if (interactable == null) return;

        if (interactable.TryGetComponent(out IPlaceable placeable)) _pickableSystem.Place(placeable);
    }

    public InteractUIData OnAcceptUI(GasPosition interactable)
    {
        return new InteractUIData("Put On Gas Stove");
    }
}


public enum IngredientLevel
{
    None = 0,
    Low = 1,
    Middle = 2,
    High = 3,
}
