using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TasteViewer : MonoBehaviour
{

    [SerializeField] Slider _sweet;

    [SerializeField] Slider _salty;

    [SerializeField] Slider _sour;

    [SerializeField] Slider _umami;

    [SerializeField] Slider _bitter;



    public void GetFlavor(Ingredient ingredient)
    {
     /*   ingredient.GetData();*/
   
    }

/*    public void GetFlavor(DishData dish)
    {
        FlavorData flavorData = dish.ingredients.Flavor;

        UpdateFlavor(flavorData, _sweet, BasicTaste.Sweet);

        UpdateFlavor(flavorData, _salty, BasicTaste.Salty);

        UpdateFlavor(flavorData, _sour, BasicTaste.Sour);

        UpdateFlavor(flavorData, _bitter, BasicTaste.Bitter);
    }*/

    private void UpdateFlavor(FlavorData flavorData, Slider slider, BasicTaste basicTaste)
    {
        TasteData temp = flavorData.ToList.Find(item => item.tasteName == basicTaste.ToString());

        slider.value = temp.value;
    }
}
