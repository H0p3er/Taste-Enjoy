using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ContainerVFXSystem : MonoBehaviour
{
    [SerializeField] Renderer _volumeRenderer;

    [SerializeField] MeshRenderer[] _meshRenderers;

    [SerializeField] ParticleSystem _boilingParticle;

    [SerializeField] float _volumeRatio;



    [SerializeField, HideInInspector] CookingPotContainerSystem _containerSystem;

    [SerializeField, HideInInspector] CookingPotCookableSystem _cookableSystem;

    private void Awake()
    {
        _meshRenderers = GetComponentsInChildren<MeshRenderer>();

        _containerSystem = gameObject.GetOrAddComponent<CookingPotContainerSystem>();

        _cookableSystem = gameObject.GetOrAddComponent<CookingPotCookableSystem>();


    }


    private void OnEnable()
    {
        if (_containerSystem != null) {
            _containerSystem.Volume += UpdateVolumeVisual;
        }

        if (_cookableSystem != null) {
            _cookableSystem.IsCooking += Boilling;
        }
    }

    private void OnDisable()
    {
        if (_containerSystem != null) {
            _containerSystem.Volume -= UpdateVolumeVisual;
        }


        if (_cookableSystem != null)
        {
            _cookableSystem.IsCooking -= Boilling;
        }
    }

    public void OnVisiable(bool visiable)
    {
        for (int i = 0; i < _meshRenderers.Length; i++)
        {
            _meshRenderers[i].enabled = visiable;
        }
    }


    public void UpdateVolumeVisual(float volume)
    {
/*        Debug.Log("Update Volume");*/

        _volumeRatio = _volumeRenderer.material.GetFloat("_Liquid_Fill_Height");
        
        StartCoroutine(
            LerpValue(_volumeRatio, volume, 1f, (value) =>
                {
                    _volumeRatio = value;
                    _volumeRenderer.material.SetFloat("_Liquid_Fill_Height", value);
                }   
            )
        );

        

    }

    IEnumerator LerpValue(float from, float to, float duration, Action<float> onValueChanged)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float value = Mathf.Lerp(from, to, t);
            onValueChanged?.Invoke(value);
            yield return null;
        }

        // Đảm bảo kết thúc chính xác
        onValueChanged?.Invoke(to);
    }

    public void Boilling(CookingPotCookableData cookableData)
    {
        if (cookableData.IsCooking) _boilingParticle.Play();
            else _boilingParticle.Stop();
    }
}

