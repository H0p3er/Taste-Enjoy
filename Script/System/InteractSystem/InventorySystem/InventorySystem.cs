using System;
using System.Collections.Generic;
using UnityEngine;

public partial class InventorySystem : MonoBehaviour
{
    public event Action<InventorySlot, byte> Slot;

    const byte _slotCapacity = 2;
    [SerializeField] byte _currentIndex = 0;
    [SerializeField] List<InventorySlot> _inventorySlots = new (_slotCapacity);
    [SerializeReference] GameObject _currentInteractable;
    [SerializeField] InputReader _inputReader;
    [SerializeField,HideInInspector] PlayerInteractSystem _interactSystem;
    [SerializeField,HideInInspector] InteractableFinder _objectFinder;
    private void Awake()
    {
        if (TryGetComponent(out Player player)) {
            _inputReader = player.inputReader;
/*            _pickupPosition = player.pickupPosition;*/
        }

        _interactSystem = gameObject.GetOrAddComponent<PlayerInteractSystem>();
        _objectFinder = gameObject.GetOrAddComponent<InteractableFinder>();
        
        _currentIndex = 0;

        _inventorySlots.Add(new InventorySlot());
        _inventorySlots.Add(new InventorySlot());
    }   
    #region Input Subcription
    private void OnEnable()
    {
        /*        Debug.Log("PickupHandler Enable");*/ 
        if (_inputReader != null) {
            _inputReader.Switch += OnSwitchSlot;

            _inputReader.Drop += OnDrop;
        }

        if (_objectFinder != null) _objectFinder.Interact += GetCurrentInteractable;

        if (_interactSystem != null)
        {
            _interactSystem.InteractAction += OnInteractAction;
        }   
    }
    private void OnDisable()
    {
        if (_inputReader != null)
        {
            _inputReader.Switch -= OnSwitchSlot;

            _inputReader.Drop -= OnDrop;
        }

        if (_interactSystem != null)
        {
            _interactSystem.InteractAction -= OnInteractAction;
        }

        if (_objectFinder != null) _objectFinder.Interact -= GetCurrentInteractable;
    }
    #endregion
    public GameObject CurrentInteractor => _inventorySlots[_currentIndex].interactor;
}
public partial class InventorySystem
{
    private void OnSwitchSlot(bool isSwitch)
    {
        if (isSwitch) _currentIndex ^= 1;
    }
    private void GetCurrentInteractable(IInteractable target, Vector3 foundPosition)
    {
        if (target == null) return;

        _currentInteractable = target.Instance;

    }
    private void OnInteractAction(InteractAction characterAction)
    {
        switch (characterAction)
        {
            case InteractAction.Pickup:
                OnPickup();
                break;

            case InteractAction.Place:
                OnPlace();
                break;

            default:
                /*       Debug.Log("No Pickup||Place");*/
                break;
        }

        Slot.Invoke(_inventorySlots[_currentIndex], _currentIndex);

        _currentInteractable = null;
    }   
    private void OnPlace()
    {
        /*        Debug.Log("On Place");*/

        if (_inventorySlots[_currentIndex].IsEmpty()) return;

        if (!RaycastSystem.GetInteractableByRaycast(out RaycastHit hit)) return;

        if (!_currentInteractable.TryGetComponent(out IPlaceable placeable)) return;

        _inventorySlots[_currentIndex].Place(placeable, hit.point, Vector3.zero);
    }
    private void OnDrop(bool isDrop)
    {
        /*Debug.Log("On Drop");*/

        if (!isDrop || _inventorySlots[_currentIndex].IsEmpty()) return;

        if (!RaycastSystem.GetPlaceableByRaycast(out RaycastHit hit)) return;

        _inventorySlots[_currentIndex].Place(null, hit.point, Vector3.zero);
    }
    private void OnPickup()
    {
        /*        Debug.Log("On Pickup");*/

        if (_currentInteractable == null)
        {
            return;

        }


        if (!_currentInteractable.TryGetComponent(out IPickable pickable))
        {
            /*            Debug.Log("Object don't have Pickable Data");*/
            return;
        }

        if (!pickable.TryGetValue(out PickableData pickableData))
        {
            /*            Debug.Log("Object is have Pickable Data");*/
            return;
        }

        if (!TryGetEmptySlot((byte)pickableData.slotCost, out byte i))
        {
            Debug.Log("No remain slot");
            return;
        }

        _inventorySlots[i].Set(pickable);
    }
    private bool TryGetEmptySlot(in byte slotCost, out byte remainIndex)
    {
        remainIndex = GetEmptySlotIndex();
        if (IsRemainSlot(slotCost))
        {
            /*           Debug.Log("Slot Remain Index:" + remainIndex);*/
            return true;
        }
        return false;
    }
    private bool IsRemainSlot(in byte slotCost)
    {
        /*        Debug.Log("Current Slot Cost:" + GetCurrentSlotCost());*/

        if (GetCurrentSlotCost() + slotCost <= _slotCapacity) return true;

        return false;
    }
    private byte GetEmptySlotIndex()
    {
        byte i = _currentIndex;

        if (_inventorySlots[i].IsEmpty()) return i;

        i ^= 1;

        if (_inventorySlots[i].IsEmpty()) return i;

        return 100;
    }
    private byte GetCurrentSlotCost()
    {
        byte result = 0;

        byte i = _currentIndex;

        result += _inventorySlots[i].slotCost;

        i ^= 1;

        result += _inventorySlots[i].slotCost;

        return result;
    }
    public bool IsContain(IInteractable interactable)
    {
        GameObject gameObject = interactable.Instance;

        for (int i = 0; i < _inventorySlots.Count; i++)
        {
            if (!_inventorySlots[i].IsEmpty() && _inventorySlots[i].interactor.Equals(gameObject)) return true;
        }
        return false;
    }

}