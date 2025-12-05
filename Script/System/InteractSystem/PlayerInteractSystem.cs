using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Events;


public class PlayerInteractSystem : MonoBehaviour, ICharacterInteract
{
    public event UnityAction<InteractAction> InteractAction = delegate { };

    public event UnityAction<InteractAnimationData> Animation = delegate { };

    [Header("References")]
    [SerializeField, HideInInspector] InteractableFinder _objectFinder;

    [SerializeField] InputReader _inputReader;

    [SerializeField, HideInInspector] InventorySystem _inventorySystem;

    [SerializeField, HideInInspector] InteractUISystem interactUI;

    [SerializeField] bool _isInteracting;

    Coroutine _interactCoroutine;
    private void Awake()
    {
        this.enabled = false;
        if (TryGetComponent(out Player player)) _inputReader = player.inputReader;

        _inventorySystem = gameObject.GetOrAddComponent<InventorySystem>();
        _inventorySystem.enabled = false;

        _objectFinder = gameObject.GetOrAddComponent<InteractableFinder>();
        _objectFinder.enabled = false;

        _inventorySystem.enabled = true;
        this.enabled = true;
        _objectFinder.enabled = true;
 
           
    }

    #region Input Subcription
    private void OnEnable()
    {
        /*        Debug.Log("InteractHandler Enable");*/

        if (_inputReader != null) _inputReader.Interact += OnInteract;

        if (_objectFinder != null) _objectFinder.Interact += OnInteract;

    }

    private void OnDisable()
    {
        if (_inputReader != null) _inputReader.Interact -= OnInteract;

        if (_objectFinder != null) _objectFinder.Interact -= OnInteract;
    }
    #endregion

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    private void OnInteract(bool interacting) => _isInteracting = interacting;

    private void OnInteract(IInteractable target, Vector3 foundPosition)
    {      
        if (target == null) return;

        _interactCoroutine ??= StartCoroutine(InteractCoroutine(target));



    }

    private IEnumerator InteractCoroutine(IInteractable target)
    {

        InteractAction action = target.Accept(_inventorySystem.CurrentInteractor);

        Animation.Invoke(new InteractAnimationData(action, InteractAnimationData.State.Start));

        do
        {
            if (_inventorySystem.IsContain(target)) break;

            Debug.Log("Interact Action:" + action);

            target.OnInteract(_inventorySystem.CurrentInteractor, action);

            InteractAction.Invoke(action);

            Animation.Invoke(new InteractAnimationData(action, InteractAnimationData.State.Running));

            yield return new WaitForSeconds(TickSystem.INTERACT_TICK_RATE);

        } while (_isInteracting && IsContinousAction(action));


        Animation.Invoke(new InteractAnimationData(action, InteractAnimationData.State.End));

        /*      Debug.Log("Stop Interact:" + action);*/

        _interactCoroutine = null;

    }

    public bool IsContinousAction(InteractAction type)
    {
        return type == global::InteractAction.Pouring || type == global::InteractAction.GetWater;
    }

    /*
    void Update()
    {
        if (Time.frameCount % 3 != 0) return; 

        if (RaycastSystem.RaycastByCamera(out RaycastHit hit))
        {
            var interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {

            }
        }
    }
*/
}




public interface ICharacterInteract
{
    public BodyLayer BodyLayer => BodyLayer.UpperBody;


    /*    void Pickup1Hand() { }
        void Pickup2Hand() { }
        void Drop1Hand() { }
        void Drop2Hand() { }
        void Pouring() { }
        void PressButton() { }
        void OpenDoor() { }
        void OpenRefrigerator() { }
        void Taste() { }*/
}



public class GhostPlacer : MonoBehaviour
{
    [SerializeField] Material validMaterial;
    [SerializeField] Material invalidMaterial;
    [SerializeField] LayerMask placeabletLayer;

    private GameObject ghostObject;
    private Renderer ghostRenderers;


    public void StartPlacing(GameObject prefab)
    {

        ghostObject = Instantiate(prefab);

        ghostRenderers = ghostObject.GetComponent<Renderer>();

        ghostRenderers.material = validMaterial;
    }

    void Update()
    {

        if (ghostObject == null) return;

        if (RaycastSystem.RaycastByCameraToPlaceObject(out RaycastHit hit, placeabletLayer))
        {
            bool canPlace = CanPlaceHere(hit.point);
            ghostRenderers.material = canPlace ? validMaterial : invalidMaterial;
            if (canPlace) ghostObject.transform.position = hit.point;
        }
    }

    void PlaceObject(Vector3 position)
    {
        Instantiate(ghostObject, position, Quaternion.identity);
        Destroy(ghostObject);
        ghostObject = null;
    }

    private Collider[] overlapResults = new Collider[10]; // Tối đa 10 collider chạm

    bool CanPlaceHere(Vector3 position)
    {
        Vector3 halfExtents = ghostObject.transform.localScale / 2;
        Quaternion rotation = ghostObject.transform.rotation;
        int hitCount = Physics.OverlapBoxNonAlloc(position, halfExtents, overlapResults, rotation);
        return hitCount == 0;
    }

}


public class RaycastSystem
{
    static readonly int _interactableLayer = LayerMask.GetMask("Interactable");
    static readonly int _placeableLayer = LayerMask.GetMask("Placeable");
    static readonly int _obstacleLayer = LayerMask.GetMask("Default");

    public static bool GetInteractableByRaycast(out RaycastHit hit)
    {
        return Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 7f, _interactableLayer, QueryTriggerInteraction.Collide);
    }

    public static bool RaycastByCameraToPlaceObject(out RaycastHit hit, LayerMask layerMask)
    {
        return Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 7f, layerMask);
    }

    public static bool GetPlaceableByRaycast(out RaycastHit hit)
    {
        return Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 7f, _placeableLayer, QueryTriggerInteraction.Collide);
    }


}


public static class TickSystem
{
    public const float INTERACT_TICK_RATE = 0.1f;

    public const float TICK_RATE = 0.02f;
}