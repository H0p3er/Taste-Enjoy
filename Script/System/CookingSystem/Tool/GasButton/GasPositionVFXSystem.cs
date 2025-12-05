using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GasPositionVFXSystem : MonoBehaviour
{
    [SerializeField] GasPosition _gasPosition;

    public GameObject Instance => gameObject;

    [SerializeField] Fire _fireLevel;

    [SerializeField, HideInInspector] Coroutine _fireCoroutine;

    private void Awake()
    {
        _gasPosition = gameObject.GetOrAddComponent<GasPosition>();

    }

    private void OnEnable()
    {
        if (_gasPosition != null) _gasPosition.Fire += SetFire;
    }

    private void OnDisable()
    {
        if (_gasPosition != null) _gasPosition.Fire -= SetFire;
    }


    private void SetFire(Fire fireLevel)
    {
        _fireLevel = fireLevel;

        if (_fireCoroutine != null) StopCoroutine(_fireCoroutine);

        if (_fireLevel > 0) _fireCoroutine = StartCoroutine(FireCoroutine());
    }



    IEnumerator FireCoroutine()
    {
        while (_fireLevel != 0)
        {
/*            Debug.Log("Is Firing");*//*
            _currentCookable.ForEach(item => item.OnCook(_fireLevel));*/
            yield return new WaitForSeconds(1f);
        }

    }


}