using UnityEngine;
using Unity.Collections;
using System;
using UnityEngine.Events;
using System.Collections;

public class CookingPotCookableSystem : MonoBehaviour, ICookable, IReadonlyData<RecipeData>
{
    public event UnityAction<CookingPotCookableData> IsCooking = delegate { };

    [SerializeField] CoookingPotCookableView _cookingPotCookableView;

    [SerializeField] GasPosition _gasPosition;

    [SerializeField] RecipeView _recipeView;

    [SerializeField] RecipeManagerSO _recipeSO;

    [SerializeField, HideInInspector] CookingPot _cookingPot;

    [SerializeField, HideInInspector] CookingPotContainerSystem _containerSystem;

    [SerializeField, HideInInspector] Coroutine _cookingCoroutine;

    private void Awake()
    {
        _cookingPot = gameObject.GetOrAddComponent<CookingPot>();

        _containerSystem = gameObject.GetOrAddComponent<CookingPotContainerSystem>();

        _recipeView = new RecipeView();
    }

    public void SetGasPosition(GasPosition gasPosition)
    {

        if (gasPosition == null && _gasPosition != null) {
            _cookingPotCookableView.TrySetValue(new CookingPotCookableData(Fire.None));
            _gasPosition.Fire -= OnCook;
        }

        _gasPosition = gasPosition;

        if (_gasPosition != null)
        {
            _gasPosition.Fire += OnCook;
            
        }
    
    }

    public void OnCook(Fire fire)
    {
       /* Debug.Log("On Cook");*/

        _cookingPotCookableView.TrySetValue(new CookingPotCookableData(fire));

        if (_cookingCoroutine != null) StopCoroutine(_cookingCoroutine);

        OnCooked();

    }


    public void OnCooking()
    {
        if (_cookingCoroutine == null) _cookingCoroutine = StartCoroutine(CookCoroutine());          
    }

    public void OnCooked()
    {
        _containerSystem.TryGetValue(out IngredientListData ingredientsData);

        (bool, RecipeData) isRecipe = _recipeSO.IsRecipe(ingredientsData);

        if (isRecipe.Item1)
        {
            _recipeView.TrySetValue(isRecipe.Item2);

        } else
        {
            FlavorData flavorData = ingredientsData.Flavor;

            RecipeData recipeData = new ("New Recipe?!!", ingredientsData, flavorData);

            _recipeView.TrySetValue(recipeData);

            recipeData.Dispose();

            flavorData.Dispose();
        }

        isRecipe.Item2.Dispose();

        _containerSystem.TrySetValue(ingredientsData);

        ingredientsData.Dispose();


    }

    public bool TryGetValue(out RecipeData data)
    {
        return _recipeView.TryGetValue(out data);
    }


    private IEnumerator CookCoroutine()
    {
        bool flag;

        _cookingPotCookableView.TryGetValue(out CookingPotCookableData cookableData);

        IsCooking.Invoke(cookableData);


        float elapsed = 0f;

        do
        {


            _containerSystem.TryGetValue(out IngredientListData ingredientsData);

            IngredientListData mainIngredient = ingredientsData.GetMainIngredient(Allocator.Temp);

            flag = cookableData.IsCooking;

            IngredientChange(ref ingredientsData, cookableData.fireLevel);

            _containerSystem.TrySetValue(ingredientsData);

            mainIngredient.Dispose();

            ingredientsData.Dispose();

            yield return null;

        } while (flag);

        _cookingCoroutine = null;

        OnCooked();
    }


    IEnumerator LerpValue(float from, float to, float duration, Action<float> onValueChanged)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float value = Mathf.Lerp(from, to, t);
            onValueChanged?.Invoke(value);
            yield return null;
        }

        // Đảm bảo kết thúc chính xác
        onValueChanged?.Invoke(to);
    }


    private void IngredientChange(ref IngredientListData ingredientListData, Fire fire)
    {
        for (int i = 0; i < ingredientListData.Length; i++)
        {
            IngredientData ingredient = new (ingredientListData[i], ingredientListData.allocator);

            IngredientCookableData cookableData = ingredient.cookableData;

            cookableData.cookingTime -= (float)fire;

            ingredient.cookableData = cookableData;

            ingredientListData[i].Dispose();

            ingredientListData[i] = ingredient;
        }
    }


    public bool TryGetValue(out IngredientCookableData data)
    {
        throw new NotImplementedException();
    }

    public void TrySetValue(in IngredientCookableData data)
    {
        throw new NotImplementedException();
    }

}

