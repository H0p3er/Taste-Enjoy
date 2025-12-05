using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] List<InventorySlotUI> _inventorySlot = new (3);

    [SerializeField] Color _currentSlotBorder;

    [SerializeField] Color _remainSlotBorder;

    [SerializeField] InputReader _inputReader;

    [SerializeField] InventorySystem _inventorySystem;

    byte _currentIndex = 0;

    private void Awake()
    {
        _currentIndex = 0;
        ChangeCursor(_currentIndex);
    }

    private void OnEnable()
    {
        if (_inputReader != null) _inputReader.Switch += OnSwitch;

        if (_inventorySystem) _inventorySystem.Slot += ChangeInventory;
    }

    private void OnDisable()
    {
        if (_inputReader != null) _inputReader.Switch -= OnSwitch;

        if (_inventorySystem) _inventorySystem.Slot -= ChangeInventory;
    }

    private void OnSwitch(bool isSwitch)
    {
        if (isSwitch) _currentIndex ^= 1;

        ChangeCursor(_currentIndex);
    }


    private void ChangeCursor(int index)
    {
        if (!_inventorySlot.ContainIndex(index))
        {
            Debug.Log("Index Out Of Range");
            return;
        }

        _inventorySlot[index].border.DOColor(_currentSlotBorder, 1f);

        for (int i = 0; i < _inventorySlot.Count; i++)
        {
            if (i != index) _inventorySlot[i].border.DOColor(_remainSlotBorder, 1f);
        }
    }

    public void ChangeInventory(InventorySlot inventorySlot, byte index)
    {
        if (!_inventorySlot.ContainIndex(index))
        {
            Debug.Log("Index Out Of Range");
            return;
        }

        _inventorySlot[index].center.sprite = inventorySlot.image;      
    }
}

[Serializable]
public class InventorySlotUI
{
    public Image border;
    public Image center;
}