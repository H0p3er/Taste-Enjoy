using UnityEngine;

public class LiquidVFXSystem : MonoBehaviour
{
    [SerializeField, HideInInspector] Liquid _instance;

    [SerializeField] MeshRenderer[] _meshRenderers;

    private void Awake()
    {
        _instance = gameObject.GetOrAddComponent<Liquid>();

        _meshRenderers = gameObject.GetComponentsInChildren<MeshRenderer>();
    }
    public void OnVisiable(bool visiable)
    {
        for (int i = 0; i < _meshRenderers.Length; i++)
        {
            _meshRenderers[i].enabled = visiable;
        }
    }
}