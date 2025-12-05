using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameObjectExtension
{
    public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
    {
        T component = gameObject.GetComponent<T>();
        if (component == null)
        {
            component = gameObject.AddComponent<T>();
        }
        return component;
    }
/*
    public static List<T> GetComponentInChildren<T>(this GameObject gameObject) where T : Component
    {

        T thisComponent = gameObject.GetComponent<T>();

        T[] childCompoent = gameObject.GetComponentsInChildren<T>();

        List<T> result;

        if (thisComponent != null || childCompoent.Length <= 0) result = new();
        else return null;

        if (thisComponent != null) result.Add(thisComponent);

        if (childCompoent.Length > 0) {
            for (int i = 0; i < childCompoent.Length; i++)
            {
                result.Add(childCompoent[i]);
            }
        }       
        return result;
    }*/

}
