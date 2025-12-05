using UnityEngine;
using UnityEngine.UI;

public class MusicSlider : MonoBehaviour
{
    [SerializeField] Slider _slider;

    [SerializeField] AudioManager _audioManager;


    private void Awake()
    {
        if (_slider == null) _slider = gameObject.GetOrAddComponent<Slider>();
        
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(_audioManager.SetMusicVolume);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(_audioManager.SetMusicVolume);
    }

    private void Start()
    {
        _slider.value = _audioManager.GetMusicVolume();
    }
}
