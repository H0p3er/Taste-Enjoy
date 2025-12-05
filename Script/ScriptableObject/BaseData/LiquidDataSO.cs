using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Liquid", menuName = "ScriptableObjects/Ingredients/Type/Liquid")]
[Serializable]
public class LiquidDataSO : IngredientDataSO
{
    [SerializeField] public float currentVolume;

}
