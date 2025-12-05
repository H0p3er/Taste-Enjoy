using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerTasteSystem : MonoBehaviour
{
    [SerializeField] InputReader _inputReader;

    [SerializeField] FlavorRatingSO _flavorScore;

    private void OnEnable()
    {
        /*       Debug.Log("ObjectFinder Enable");*/
        if (_inputReader != null)
        {
            _inputReader.Taste += GetTaste;
        }
    }

    private void OnDisable()
    {
        if (_inputReader != null)
        {
            _inputReader.Taste -= GetTaste;
        }
    }

    private void GetTaste(bool taste)
    {
        if (!taste) return;

        if (!RaycastSystem.GetInteractableByRaycast(out RaycastHit hit)) return;

        if (!hit.collider.gameObject.TryGetComponent(out IEatable eatable)) return;

        if (!eatable.IsEatable) return;

        if (eatable.TryGetValue(out FlavorData flavorData))
        {
            _flavorScore.CaculateTaste(flavorData);

            eatable.OnEat();
        }

        flavorData.Dispose();
        
    }
}

public class FlavorUISystem : MonoBehaviour
{
    [SerializeField] TMP_Text rating;
}