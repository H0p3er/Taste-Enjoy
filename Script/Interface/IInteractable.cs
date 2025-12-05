using System.Data;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Marker for an object that can be interacted by Character
/// </summary>
public interface IInteractable 
{
    public GameObject Instance { get; }


    public InteractUIData AcceptUI(GameObject gameObject);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="gameObject"></param>
    /// <returns>Action for Animator to handle</returns>
    public InteractAction Accept(GameObject gameObject);

    public void OnInteract(GameObject gameObject, InteractAction type);
}
