using System.Data.SqlTypes;
using UnityEngine;

public class PlayerPickupCommand : 
    IPlayerCommand<INullable ,IPickable>

{

    public void Execute(PlayerInteractSystem player, INullable source, IPickable target)
    {
        Debug.Log("Pickup");
        Execute(player, target as IPickable);
    }


    public void Execute(PlayerInteractSystem source, IPickable target)
    {

    }
}