using UnityEngine;

public class ActiveCookCommand : IInteractableCommand<GasButton,GasPosition>
{

    public void Execute()
    {

    }

    void IInteractableCommand<GasButton, GasPosition>.Execute(GasButton source, GasPosition target)
    {
       
    }

}

