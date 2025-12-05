using UnityEngine;

public class LiquidInteractSystem : MonoBehaviour, IInteractor<CookingPot>
{
    [SerializeField, HideInInspector] Liquid _instance;

    public GameObject Instance => gameObject;

    private void Awake()
    {
        _instance = gameObject.GetOrAddComponent<Liquid>();
    }

    public InteractAction OnAccept(CookingPot cookingPot)
    {
        return InteractAction.Place;
    }

    public void Interact(CookingPot interactable)
    {
        if (!interactable.TryGetComponent(out IPlaceable placeable)) return;

        Debug.Log(this.name + " add to" + interactable.name);
    }

    public InteractUIData OnAcceptUI(CookingPot interactable)
    {
        throw new System.NotImplementedException();
    }
}
