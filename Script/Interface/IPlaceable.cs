using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public interface IPlaceable
{
    public GameObject Instance { get; }
    public void OnPlace<T>(T interactable) where T : IInteractable;
}
