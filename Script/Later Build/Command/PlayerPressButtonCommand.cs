using UnityEngine;
using UnityEngine.UI;

public class PlayerPressButtonCommand : 
    IInteractableCommand<PlayerInteractSystem, GasButton>
{

    public void Execute(PlayerInteractSystem player, GasButton target)
    {
        if (target is GasButton gasButton)
        {
            Debug.Log("Press Button Excute");
  
        }
    }
}

