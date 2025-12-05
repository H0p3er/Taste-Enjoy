
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Vị trí đặt nồi 
/// </summary>
public partial class GasPosition : MonoBehaviour
{
    public event UnityAction<Fire> Fire = delegate { };

    [SerializeField] GasButton _gasButton;
    [SerializeField] SFXSystem _soundHandler;
    [SerializeField] GasPositionVFXSystem _VFXHandler;

    private void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Interactable");

        _soundHandler = gameObject.GetOrAddComponent<SFXSystem>();

/*        _soundHandler.LoadAudioLibrary("SoundEffect/GasPosition");*/

        _VFXHandler = gameObject.GetOrAddComponent<GasPositionVFXSystem>();

    }

    private void OnEnable()
    {
        if (_gasButton != null) _gasButton.Fire += OnFire;
    }

    private void OnDisable()
    {
        if (_gasButton != null) _gasButton.Fire -= OnFire;
    }

    private void OnFire(Fire fire) {
        PlaySoundByFire(fire);
        Fire.Invoke(fire);
    }

    private void PlaySoundByFire(Fire fire) {
        switch (fire)
        {
            case global::Fire.None:
                _soundHandler.StopSoundByName("SFX_GasPosition_OnFire");
                break;
            case global::Fire.LowHeat:
                _soundHandler.PlaySoundByName("SFX_GasPosition_OnFire");
                break;
            case global::Fire.HighHeat:
                _soundHandler.PlaySoundByName("SFX_GasPosition_Level3");
                break;
            case global::Fire.MediumHeat:
                _soundHandler.PlaySoundByName("SFX_GasPosition_Level2");
                break;
            default:
                _soundHandler.StopAllSound();
                break;
        }
    }
    
    public GameObject Instance => gameObject;
}

public partial class GasPosition : IInteractable
{
    public InteractAction Accept(GameObject gameObject)
    {
        if (gameObject == null) return InteractAction.Default;

        if (gameObject.TryGetComponent(out IInteractor<GasPosition> interactor)) return interactor.OnAccept(this);

        return InteractAction.Default;
    }

    public InteractUIData AcceptUI(GameObject gameObject)
    {
        if (gameObject == null) return new InteractUIData();

        if (gameObject.TryGetComponent(out IInteractor<GasPosition> interactor)) return interactor.OnAcceptUI(this);

        return new InteractUIData();
    }

    public void OnInteract(GameObject gameObject, InteractAction type)
    {
        if (gameObject == null) return;

        if (gameObject.TryGetComponent(out IInteractor<GasPosition> interactor)) interactor.Interact(this);


    }
}

public partial class GasPosition : IPlaceable
{
    [SerializeField] CookingPot _cookingPot;

    public void OnPlace<T>(T interactable) where T : IInteractable
    {
        if (interactable is CookingPot cookingPot) _cookingPot = cookingPot;
    }

}