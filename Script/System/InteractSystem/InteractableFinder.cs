using UnityEngine;
using UnityEngine.Events;

public class InteractableFinder : MonoBehaviour
{
    public event UnityAction<IInteractable, Vector3> Interact = delegate { };

    public event UnityAction<IInteractable> InteractableFound = delegate { };

    public event UnityAction<IEatable> EatableFound = delegate { };

    [SerializeField] InputReader _inputReader;

    private void Awake()
    {
        if (TryGetComponent(out Player player)) _inputReader = player.inputReader;  
    }

    private void Update()
    {
        if (Time.frameCount % 3 != 0) return;

        if (!RaycastSystem.GetInteractableByRaycast(out RaycastHit hit)) {
            InteractableFound.Invoke(null);
            EatableFound.Invoke(null);
            return;
        }
        

        if (hit.collider.gameObject.TryGetComponent(out IInteractable interactable)) 
            InteractableFound.Invoke(interactable);
         
        if (hit.collider.gameObject.TryGetComponent(out IEatable eatable)) 
            EatableFound.Invoke(eatable);
    }


    #region Input Subcription
    private void OnEnable()
    {
 /*       Debug.Log("ObjectFinder Enable");*/
        if (_inputReader != null)
        {
            _inputReader.Interact += FindInteractable;
        }
    }
    private void OnDisable()
    {
        if (_inputReader != null)
        {
            _inputReader.Interact -= FindInteractable;
        }
    }
    #endregion
    private void FindInteractable(bool isInteracting)
    {
        /*        _inputReader.CheckEventOrder();*/

        if (!isInteracting) return;

        if (!RaycastSystem.GetInteractableByRaycast(out RaycastHit hit)) return;

        if (!hit.collider.gameObject.TryGetComponent(out IInteractable interactable)) return;

        /*Debug.Log("Object Found:" + hit.collider.gameObject.name);*/

        Interact.Invoke(interactable, hit.point);
    }
}

