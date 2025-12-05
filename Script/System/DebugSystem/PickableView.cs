using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class PickableView : IData<PickableData>
{
    [SerializeField] InventorySlotCost slotCost;

    [SerializeField] Vector3 pickupPosition;

    [SerializeField] Sprite inventoryIcon;

    public bool TryGetValue(out PickableData data)
    {
        data = new PickableData();
        return true;
    }

    public void TrySetValue(in PickableData data)
    {
        throw new NotImplementedException();
    }
}
