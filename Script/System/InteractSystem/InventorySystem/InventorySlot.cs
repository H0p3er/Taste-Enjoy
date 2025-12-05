using System;
using UnityEngine;
using UnityEngine.UI;


[Serializable]
public class InventorySlot : IDisposable
{
    [SerializeReference] public GameObject interactor;
    public Sprite image;
    public byte slotCost;

    public InventorySlot()
    {
        interactor = null;
        image = null;
        slotCost = 0;
    }

    public void Set(IPickable pickable)
    {
        interactor = pickable.Instance;

        if (pickable.TryGetValue(out PickableData data))
        {
            slotCost = (byte)data.slotCost;
            image = data.inventoryIcon;
        }

        pickable.OnPickup();
    }

    public void Place(IPlaceable placeable, Vector3 position, Vector3 offset)
    {
        if (placeable == null) {
            interactor.transform.parent = null;
            interactor.transform.position = position;
        } else
        {
            interactor.transform.parent = placeable.Instance.transform;
            interactor.transform.localPosition = Vector3.zero + offset;
           
        }

        if (interactor != null && interactor.TryGetComponent<IPickable>(out IPickable pickable))
        {
            pickable.Place(placeable);
        }

        Dispose();

    }

    public bool IsEmpty()
    {
        return interactor == null;
    }

    public void Dispose()
    {        

        if (interactor != null) interactor = null;

        if (image != null) image = null;

        slotCost = 0;
    }
}
