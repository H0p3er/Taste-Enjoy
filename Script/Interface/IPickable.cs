using UnityEngine;

public interface IPickable : IData<PickableData>
{
    public GameObject Instance { get; }

    public void OnPickup();

    public void Place(IPlaceable placeable);
}
