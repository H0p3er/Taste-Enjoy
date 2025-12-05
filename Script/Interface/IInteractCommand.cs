using System;
using System.Collections;
using UnityEngine;

public interface IInteractableCommand<A,B> : IInteractionCommand
{

    /// <summary>
    /// Interact between object
    /// </summary>
    /// <param name="source"></param>
    /// <param name="target"></param>
    void Execute(A source, B target);
}



public interface IInteractionCommand
{

}

public interface IPlayerCommand<A, B> : IInteractionCommand
{
    /// <summary>
    /// Interact between object by player
    /// </summary>
    /// <param name="player"></param>
    /// <param name="source"></param>
    /// <param name="target"></param>
    void Execute(PlayerInteractSystem player, A source, B target);

}


public interface IContinuousCommand<A,B>: IInteractionCommand
{
    /// <summary>
    /// Interact between object
    /// </summary>
    /// <param name="source"></param>
    /// <param name="target"></param>
    IEnumerator Execute(A source, B target);
}