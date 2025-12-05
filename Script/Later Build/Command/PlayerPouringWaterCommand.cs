

using System.Collections;
using UnityEngine;

public class PlayerPouringWaterCommand :  
    IPlayerCommand<CookingPot,CookingPot>,
    IContinuousCommand<CookingPot, CookingPot>
{

    public void Execute(PlayerInteractSystem player, CookingPot source, CookingPot target)
    {
        Execute(source, target);
    }

    public IEnumerator Execute(CookingPot source, CookingPot target)
    {
        /*        while (source.CheckWater())
                {
                    target.IncreaseWater();
                    source.DecreaseWater();
                    Debug.Log("Success Pouring Water");

                    yield return null;
                }*/

        yield return null;
    }
}


public class PlayerPouringDishCommand :
    IPlayerCommand<CookingPot, CookingPot>,
    IContinuousCommand<CookingPot, CookingPot>
{


    public IEnumerator Execute(CookingPot source, CookingPot target)
    {
        yield return null;

    }

    public void Execute(PlayerInteractSystem player, CookingPot source, CookingPot target)
    {
        Execute(source, target);
    }
}
