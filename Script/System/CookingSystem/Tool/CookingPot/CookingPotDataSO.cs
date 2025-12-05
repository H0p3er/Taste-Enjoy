using System.Security.Principal;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "New Pot Data", menuName = "ScriptableObjects/Tool/CookingPot")]
public class CookingPotDataSO : ScriptableObject, 
    IReadonlyData<SFXData>, 
    IReadonlyData<PickableData>, 
    IReadonlyData<CapacityData>
{

    [Header("Container Properties")]
    [SerializeField] float _capacity;

    [Header("Pickup Properties")]
    [SerializeField] PickableData _inventorySlotCost;


    public bool TryGetValue(out SFXData data)
    {
        data = new SFXData("SoundEffect/CookingPot");
        return true;
    }

    public bool TryGetValue(out PickableData data)
    {
        data = _inventorySlotCost;
        return true;
    }

    public bool TryGetValue(out CapacityData data)
    {
        data = new (_capacity);
        return true;
    }


}


