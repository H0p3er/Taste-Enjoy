using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPlaceingObjectCommand : IPlayerCommand<IPickable,IPlaceable>
{
    public void Execute(PlayerInteractSystem player, IInteractable source, IInteractable target)
    {
        
        if (source is CookingPot cookingPot && target is GasPosition gasPosition)
        {
   
             
     
        } else if (source is Ingredient ingredient && target is CookingPot cookingPot1)
        {
   
       /*     ingredient.Drop();*/
         /*   cookingPot1.Interact(ingredient);*/
        }
    }


    public void Execute(PlayerInteractSystem player, IPickable source, IPlaceable target)
    {

    }
}


public class UnplaceingCommand : IPlayerCommand<IPickable, IPlaceable>
{
    public void Execute(PlayerInteractSystem player, IInteractable source, IInteractable target)
    {

    }

    public void Execute(PlayerInteractSystem player, IPickable source, IPlaceable target)
    {

    }
}

