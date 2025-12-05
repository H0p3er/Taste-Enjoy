using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GasButton : ButtonBehavior, IInteractable
{
    public event UnityAction<Fire> Fire = delegate { };

    [SerializeField] Fire _fire = global::Fire.None;

    [SerializeField] SFXSystem _soundHandler;

    private void Awake()
    {
        _soundHandler = gameObject.GetOrAddComponent<SFXSystem>();

/*        _soundHandler.LoadAudioLibrary("SoundEffect/GasButton");*/

        gameObject.layer = LayerMask.NameToLayer("Interactable");
    
    }

    public override void IsPress()
    {
        _fire = (_fire >= global::Fire.HighHeat) ? 0 : _fire + 1;
        Fire.Invoke(_fire);
        base.IsPress();
        _soundHandler.PlaySoundByName("SFX_GasButton_TurnOn");

    }

    public override InteractUIData AcceptUI(GameObject gameObject)
    {
        InteractUIData interactUI;

        switch (_fire)
        {
            case global::Fire.None:
                interactUI = new InteractUIData("Turn on the stove");
                break;
            case global::Fire.HighHeat:
                interactUI = new InteractUIData("Turn of the stove");
                break;
            default:
                interactUI = new InteractUIData("Adjust gas stove to level " + (int) _fire);
                break;
        }

        return interactUI;
    }

}

