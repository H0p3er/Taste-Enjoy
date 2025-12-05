
using UnityEngine;

public interface IInteractor<in A> where A : class, IInteractable
{
    public GameObject Instance { get; }

    public InteractUIData OnAcceptUI(A interactable);

    public InteractAction OnAccept(A interactable);

    public void Interact(A interactable);

}
 