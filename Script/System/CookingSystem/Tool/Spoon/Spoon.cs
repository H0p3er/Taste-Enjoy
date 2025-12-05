using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Spoon : MonoBehaviour, IInteractable
{
    [SerializeField] PickableSystem _pickableComponent;

    [SerializeField] SpoonVolumeHandler _volumeHandler;

    [SerializeField] SpoonInteractHandler _interactHandler;

    public GameObject Instance => gameObject;

    private void Awake()
    {
        if (TryGetComponent(out SpoonVolumeHandler volumeHandler)) _volumeHandler = volumeHandler;
        else _volumeHandler = gameObject.AddComponent<SpoonVolumeHandler>();
        _volumeHandler.enabled = false;

        if (TryGetComponent(out SpoonInteractHandler interactHandler)) _interactHandler = interactHandler;
        else _interactHandler = gameObject.AddComponent<SpoonInteractHandler>();
        _interactHandler.enabled = false;
    

        _volumeHandler.enabled = true;
        _interactHandler.enabled = true;

    }

    public InteractAction Accept(GameObject gameObject)
    {
        if (gameObject.TryGetComponent(out IInteractor<Spoon> interactor)) return interactor.OnAccept(this);
        
        return InteractAction.Default;
    }

    public void OnInteract(GameObject gameObject, InteractAction type)
    {
        throw new System.NotImplementedException();
    }

    public InteractUIData AcceptUI(GameObject gameObject)
    {
        throw new System.NotImplementedException();
    }
}

public class SpoonInteractHandler : MonoBehaviour, IInteractor<CookingPot>
{
    public GameObject Instance => gameObject;

    public void Interact(CookingPot interactable)
    {
        throw new System.NotImplementedException();
    }

    public InteractAction OnAccept(CookingPot interactable)
    {
        Debug.Log("Scoop");
        throw new System.NotImplementedException();
    }

    public InteractUIData OnAcceptUI(CookingPot interactable)
    {
        throw new System.NotImplementedException();
    }
}
