using Unity.Collections;
using UnityEngine;

public class DishFlavorSystem : MonoBehaviour, IEatable, IData<RecipeData>
{
    [SerializeField] Dish _dish;

    [SerializeField] RecipeView _recipeView;

    public string Name => _recipeView._name;

    public bool IsEatable => !_recipeView.IsEmpty;


    private void Awake()
    {
        _recipeView = new RecipeView();
        if (TryGetComponent(out Dish dish)) _dish = dish;
    }


    public void OnEat()
    {
        _recipeView = new();
    }

    public bool TryGetValue(out FlavorData data)
    {
        bool flag = _recipeView.TryGetValue(out RecipeData recipe);

        data = new FlavorData(recipe.flavor, Allocator.TempJob);

        recipe.Dispose();

        return flag;
    }

    public void TrySetValue(in RecipeData data)
    {
        _recipeView.TrySetValue(data);
    }

    public bool TryGetValue(out RecipeData data)
    {
        throw new System.NotImplementedException();
    }
}
