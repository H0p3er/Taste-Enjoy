using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public partial class Dish : MonoBehaviour
{
    [SerializeField] DishInteractHandler _interactSystem;

    [SerializeField] DishFlavorSystem _flavorSystem;

    public GameObject Instance => gameObject;
    private void Awake()
    {
        Instance.layer = LayerMask.NameToLayer("Interactable");

        _interactSystem = gameObject.GetOrAddComponent<DishInteractHandler>();
        _flavorSystem = gameObject.GetOrAddComponent<DishFlavorSystem>();
    }

}

public partial class Dish: IInteractable {
    public InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null) return InteractAction.Default;

        if (gameObject.TryGetComponent(out IInteractor<Dish> interactor)) return interactor.OnAccept(this);

        return InteractAction.Default;
    }

    public InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData();

        if (gameObject.TryGetComponent(out IInteractor<Dish> interactor)) return interactor.OnAcceptUI(this);

        return new InteractUIData();
    }

    public void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<Dish> interactor)) interactor.Interact(this);
    }
}

public partial class Dish : IData<DishData>
{
    public void TrySetValue(in DishData data)
    {
        _flavorSystem.TrySetValue(data.recipe);
    }

    public bool TryGetValue(out DishData data)
    {
        throw new NotImplementedException();
    }
}

public class DishInteractHandler: MonoBehaviour, IInteractor<CookingPot>
{
    public GameObject Instance => gameObject;

    public void Interact(CookingPot interactable)
    {
        throw new NotImplementedException();
    }

    public InteractAction OnAccept(CookingPot interactable)
    {
        return InteractAction.Pouring;
    }

    public InteractUIData OnAcceptUI(CookingPot interactable)
    {
        throw new NotImplementedException();
    }
}

public class DishPickableSystem : PickableSystem
{

}
