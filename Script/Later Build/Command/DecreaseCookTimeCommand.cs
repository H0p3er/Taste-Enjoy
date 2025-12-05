using UnityEngine;

public class DecreaseCookTimeCommand : IInteractableCommand<CookingPot,Ingredient>
{
    public void Execute(IInteractable source, IInteractable target)
    {
        if (source is CookingPot cookingPot && target is Ingredient ingredient)
        {

        }
    }

    public void Execute(CookingPot source, Ingredient target)
    {

    }
}

