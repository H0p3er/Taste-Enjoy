using JetBrains.Annotations;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class InteractUISystem : MonoBehaviour
{
    [SerializeField] TMP_Text _interactText;
    [SerializeField] TMP_Text _eatText;

    [Header("References")]
    [SerializeField, HideInInspector] InteractableFinder _objectFinder;
    [SerializeField, HideInInspector] InventorySystem _inventorySystem;

    private void Awake()
    {
        _objectFinder = gameObject.GetOrAddComponent<InteractableFinder>();
        _inventorySystem = gameObject.GetOrAddComponent<InventorySystem>();
    }


    private void OnEnable()
    {
        _objectFinder.InteractableFound += OnInteractableFound;
        _objectFinder.EatableFound += OnEatable;
    }


    private void OnDisable()
    {
        _objectFinder.InteractableFound -= OnInteractableFound;
        _objectFinder.EatableFound -= OnEatable;
    }

    private void OnInteractableFound(IInteractable interactable)
    {
        if (interactable == null) {
            _interactText.text = string.Empty;
            return;
        }

        InteractUIData action = interactable.AcceptUI(_inventorySystem.CurrentInteractor);

        _interactText.text = action.info.ToString();

    }


    private void OnEatable(IEatable eatable)
    {
        if (eatable == null)
        {
            _eatText.text = string.Empty;
            return;
        }

        if (!eatable.IsEatable) {
            _eatText.text = "It can't be eat/drink right now";
            return;
        }

        if (eatable.Name.Length == 0) {
            _eatText.text = "Press E to eat/drink";
        } else
        {
            _eatText.text = eatable.Name+", Press E to eat/drink";
        }
  
    }

}

