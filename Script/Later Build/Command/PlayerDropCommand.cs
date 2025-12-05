using UnityEngine;

public class PlayerDropCommand : IPlayerCommand<IInteractable, IInteractable>
{
    public void Execute(PlayerInteractSystem player, IInteractable source, IInteractable target)
    {
        if (RaycastSystem.GetInteractableByRaycast(out RaycastHit hit))
        {
            GameObject pickableObject = hit.collider.gameObject;
/*            if (pickableObject.TryGetComponent<IPickable>(out IPickable pickable))
            {
            }*/
        }

    }

    public void Execute(IInteractable source, IInteractable target)
    {
        throw new System.NotImplementedException();
    }
}