using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
public class CookingTimeAuthoring : MonoBehaviour, ISubtractable<Fire>
{
    [SerializeField] Ingredient _instance;

    [SerializeField] float _currentCookingTime;

    private void Awake()
    {
       /* if (TryGetComponent(out Vegetable instance)) _instance = instance;*/
    }

    private void OnEnable()
    {
        if (_instance != null) _instance.OnChange += OnChangeData;
    }

    private void OnDisable()
    {
        if (_instance != null) _instance.OnChange += OnChangeData;
    }

    void OnChangeData(IngredientData ingredientData) {
        _currentCookingTime = ingredientData.cookableData.cookingTime;
    }

    public void Subtract(Fire cookingSpeed) => _currentCookingTime -= (float)cookingSpeed;

}


public class TimeHandler : MonoBehaviour
{

}
