
using UnityEngine;
using KBCore;
using KBCore.Refs;
using UnityEngine.InputSystem;
using static PlayerInputActions;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "InputReader", menuName = "ScriptableObjects/Input/InputReader")]
public class InputReader : ScriptableObject, PlayerInputActions.IPlayerActions
{
    [Tooltip("Subcribe")]
    public event UnityAction<Vector2> Move = delegate { };
    public event UnityAction<Vector2> Look = delegate { };
    
    public event UnityAction<bool> Sprint = delegate { };
    public event UnityAction<bool> Jump = delegate { };
    public event UnityAction<bool> Interact = delegate { };
    public event UnityAction<bool> Drop = delegate { };
    public event UnityAction<bool> Switch = delegate { };
    public event UnityAction<bool> Taste = delegate { };
    public event UnityAction Esc = delegate { };

    PlayerInputActions inputActions;

    [Tooltip("Storage Access Value")]

    public Vector2 MoveDirection => inputActions.Player.Move.ReadValue<Vector2>();

    public Vector2 LookDirection => inputActions.Player.Look.ReadValue<Vector2>();


    void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new PlayerInputActions();
            inputActions.Player.SetCallbacks(this);
        }
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions?.Disable();
    }

    /// All method that have same name like below is automatic called by InputSystem
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Interact.Invoke(true);
        } else if (context.canceled) {
            Interact.Invoke(false);
        } else
        {
            Interact.Invoke(false);
        }
        /*            Debug.Log("Read Interact Successfully");*/

    }

    public void OnLook(InputAction.CallbackContext context)
    {
        Look.Invoke(context.ReadValue<Vector2>());
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Move.Invoke(context.ReadValue<Vector2>());
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Started:
                Sprint.Invoke(true);
                break;
            case InputActionPhase.Performed:

                break;
            case InputActionPhase.Waiting:
                Sprint.Invoke(false);
                break;
        }

    }

    public void OnJump(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Started:
                Jump.Invoke(true);
                break;
            case InputActionPhase.Performed:
                Jump.Invoke(true);
                break;
            case InputActionPhase.Waiting:
                Jump.Invoke(false);
                break;

        }
    }

    public void OnDrop(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                Drop.Invoke(true);
                break;
            default:
                Drop.Invoke(false);
                break;
        }
    }
    public void OnSwitchItem(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Switch.Invoke(true);
        }
        else
        {
            Switch.Invoke(false);
        }
    }

    public void CheckEventOrder()
    {
        var delegates = Interact.GetInvocationList();
        foreach (var d in delegates)
        {
            Debug.Log($"Method: {d.Method.Name}, Target: {d.Target}");
        }
    }

    public void OnTaste(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Taste.Invoke(true);
        }
        else
        {
            Taste.Invoke(false);
        }
    }

    public void OnEsc(InputAction.CallbackContext context)
    {
        if (context.performed) Esc.Invoke();   
    }
}
