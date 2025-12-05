using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Flavor_", menuName = "ScriptableObjects/FlavorSystem/New Flavor")]
public class FlavorDataSO : ScriptableObject, IReadonlyData<FlavorData>
{
    [SerializeField] FlavorView taste = new();

    public bool TryGetValue(out FlavorData data)
    {      
        taste.TryGetValue(out data);

        return true;
    }


    private void Awake()
    {
/*      
        taste.Add(new TasteView(BasicTaste.Sweet.ToString(), 0));
        taste.Add(new TasteView(BasicTaste.Salty.ToString(), 0));
        taste.Add(new TasteView(BasicTaste.Sour.ToString(), 0));
        taste.Add(new TasteView(BasicTaste.Bitter.ToString(), 0));
        taste.Add(new TasteView(BasicTaste.Umami.ToString(), 0));*/
    }

}
