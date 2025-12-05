using UnityEngine;

public class PlayerIdleCommand : 
    IPlayerCommand<MonoBehaviour, MonoBehaviour>
{
    public void Execute(MonoBehaviour source, MonoBehaviour target)
    {
        source.StopAllCoroutines();
        target.StopAllCoroutines();   
    }

    public void Execute(PlayerInteractSystem player, MonoBehaviour source, MonoBehaviour target)
    {
        source.StopAllCoroutines();
        target.StopAllCoroutines();
    }
}

public class InteractableIdleCommand : 
    IInteractableCommand<MonoBehaviour,MonoBehaviour>
{
    public void Execute(MonoBehaviour source, MonoBehaviour target)
    {
        source.StopAllCoroutines();
        target.StopAllCoroutines();
    }
}