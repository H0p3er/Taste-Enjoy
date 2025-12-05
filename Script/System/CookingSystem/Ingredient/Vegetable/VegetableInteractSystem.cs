using UnityEngine;

public class VegetableInteractSystem : MonoBehaviour, IInteractor<CookingPot>
{
    [SerializeField, HideInInspector] Vegetable _instance;
    [SerializeField, HideInInspector] VegetablePickableSystem _pickableComponent;

    public GameObject Instance => gameObject;

    private void Awake()
    {
        _instance = gameObject.GetOrAddComponent<Vegetable>();

        _pickableComponent = gameObject.GetOrAddComponent<VegetablePickableSystem>();
    }

    public InteractAction OnAccept(CookingPot cookingPot)
    {
        return InteractAction.Place;
    }

    public void Interact(CookingPot interactable)
    {
        Debug.Log(this.name + " add to" + interactable.name);

        if (!interactable.TryGetComponent(out IPlaceable placeable)) return;

        _pickableComponent.Place(placeable);

    }

    public InteractUIData OnAcceptUI(CookingPot interactable)
    {
        return new InteractUIData("Bỏ vào nồi");
    }
}
