using KBCore.Refs;
using UnityEngine;

public class Knife : MonoBehaviour
{
    Vector3 baseHoding;
    Vector3 firstContactCut;
    Vector3 lastContactCut;

    [SerializeField] Collider cutPart;

    [SerializeField, Anywhere] protected InputReader inputReader;
    IInteractableCommand<Knife, IInteractable> interactionCommand;
    IInteractable target;



    private void FixedUpdate()
    {
        /*interactionCommand?.Execute(this, this.target);*/
    }


    public void Interact(IInteractable target)
    {
        this.target = target;
        if (target as Ingredient)
        {
       
        }
    }


    [SerializeField] Rigidbody rb;
    protected Collider containCollider;


}