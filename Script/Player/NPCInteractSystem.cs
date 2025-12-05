using Cinemachine;
using UnityEngine;

public class NPCInteractSystem : MonoBehaviour, ICharacterInteract
{
    #region References
    [Header("References")]
    [SerializeField] CinemachineVirtualCamera _virtualCamera;
    [SerializeField] InputReader _inputReader;
/*    [SerializeField] List<PickupPosition> _pickupPosition;*/

    private void Awake()
    {
        if (TryGetComponent<NPC>(out NPC npc))
        {
/*            _pickupPosition = npc.pickupPosition;   */
            _inputReader = npc.inputReader;
        }
    }
    #endregion

    #region Input Subcription
    private void OnEnable()
    {
        if (_inputReader != null)
        {
            _inputReader.Interact += OnInteract;
            _inputReader.Drop += OnDrop;
        }
    }

    private void OnDisable()
    {
        if (_inputReader != null)
        {
            _inputReader.Interact -= OnInteract;
            _inputReader.Drop -= OnDrop;
        }
    }
    #endregion

    #region Interact Handling
    [Header("Player Interact")]

    [SerializeField] GameObject _currentHoldingItem;
    IPickable _currentPickable;
    IInteractable _currentInteractable;
    Coroutine _currentInteractCommand;

    void OnInteract(bool isInteracting)
    {
        if (isInteracting)
        {
            Interact();
        }
        else
        {
            StopInteract();
        }
    }

    void OnDrop(bool isDrop)
    {
        if (_currentHoldingItem != null) Drop();
    }

    public void Drop()
    {
        _currentHoldingItem.transform.SetParent(null);
        _currentHoldingItem = null;
        _currentPickable = null;
    }

    public void StopInteract()
    {
        if (_currentInteractCommand != null)
        {
            StopCoroutine(_currentInteractCommand);

            _currentInteractCommand = null;
        }
        if (_currentInteractable != null) _currentInteractable = null;
    }
    public void Interact()
    {
        if (RaycastSystem.GetInteractableByRaycast(out RaycastHit hit))
        {
            if (hit.collider.TryGetComponent<IInteractable>(out IInteractable interactable))
            {
                
            }
        }
    }


/*    public void Pickup()
    {
        if (_currentInteractable is MonoBehaviour behaviour && _currentInteractable is IPickable pickable)
        {
            behaviour.transform.SetParent(_pickupPosition.GetTransform(pickable.HoldingPosition));
            _currentHoldingItem = behaviour.gameObject;
            _currentPickable = pickable;
            Debug.Log("Pickup Sucessful");
        }
    }*/
    #endregion


    #region IVisitor Implementation
    public void Visit(IInteractable interactable)
    {

        if (_currentHoldingItem == null
            && interactable is IPickable pickable)
        /*    && pickable.PickableData.slotCost != InventorySlotCost.UnableToPickUp)*/
        {
          /*  CommandPool.pickUpCommand.Execute(this, interactable as IPickable);*/
        }
        else
        {
            _currentInteractable = interactable;

            Debug.Log("Interact");
        }
    }

    public void Pouring()
    {
        throw new System.NotImplementedException();
    }

    public void PressButton()
    {
        throw new System.NotImplementedException();
    }

    public void OpenDoor()
    {
        throw new System.NotImplementedException();
    }

    public void OpenRefrigerator()
    {
        throw new System.NotImplementedException();
    }

    public void Interact(IInteractable interactable)
    {
        throw new System.NotImplementedException();
    }
    /*
public void Visit(Ingredient ingredient)
{
  if (_currentHoldingItem == null)
  {
      CommandPool.pickUpCommand.Execute(this, ingredient);
  }
}

public void Visit(GasButton gasButton)
{
  Debug.Log("Press Button");
  CommandPool.playerPressButtonCommand.Execute(this, _currentInteractable, gasButton);
}

public void Visit(GasPosition gasPosition)
{
  if (_currentPickable is CookingPot cookingPot)
  {
      CommandPool.placingObjectCommand.Execute(this, cookingPot, gasPosition);
  }
}*/
    #endregion
}

