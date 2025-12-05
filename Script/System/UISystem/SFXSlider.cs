using UnityEngine;
using UnityEngine.UI;

public class SFXSlider : MonoBehaviour
{
    [SerializeField] Slider _slider;

    [SerializeField] AudioManager _audioManager;


    private void Awake()
    {
        if (_slider == null) _slider = gameObject.GetOrAddComponent<Slider>();
 
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(_audioManager.SetSFXVolume);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(_audioManager.SetSFXVolume);
    }

    private void Start()
    {
        _slider.value = _audioManager.GetSFXVolume();
    }

}