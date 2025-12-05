using UnityEngine;
using UnityEngine.Events;

public abstract class ButtonBehavior : MonoBehaviour, IInteractable
{
    public GameObject Instance => gameObject;

    public event UnityAction Press = delegate { };

    public virtual InteractAction Accept(GameObject gameObject)
    {
        return InteractAction.PressButton;
    }

    public virtual InteractUIData AcceptUI(GameObject gameObject)
    {
        return new InteractUIData("Ấn nút");
    }

    public virtual void IsPress() => Press.Invoke();

    public void OnInteract(GameObject gameObject, InteractAction type)
    {
        IsPress();
    }
}

