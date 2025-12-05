using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trash : MonoBehaviour, IInteractable
{

    // Start is called before the first frame update
    public GameObject Instance => gameObject;

    private void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }

    public InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null) return InteractAction.Default;

        if (gameObject.TryGetComponent(out IInteractor<Trash> interactor)) return interactor.OnAccept(this);

        return InteractAction.Default;
    }

    public void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<Trash> interactor)) interactor.Interact(this);

    }

    public InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData();

        if (gameObject.TryGetComponent(out IInteractor<Trash> interactor)) interactor.OnAcceptUI(this);

        return new InteractUIData();
    }
}
