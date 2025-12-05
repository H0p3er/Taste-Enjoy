using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class PickableData
{
    [SerializeField] public InventorySlotCost slotCost;

    [SerializeField] public Vector3 pickupPosition;

    [SerializeField] public Sprite inventoryIcon;
}
