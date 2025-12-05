using Cinemachine;
using KBCore.Refs;
using UnityEngine;


public class Player : Character
{
    #region References
    [Header("Player References")]
    [SerializeField, Anywhere] public CinemachineVirtualCamera virtualCamera;

    [SerializeField] public CinemachinePOV cinemachinePOV;

    #endregion

    private void Awake()
    {

        if (virtualCamera != null) cinemachinePOV = virtualCamera.GetCinemachineComponent<CinemachinePOV>();

        if (TryGetComponent(out PlayerMovementSystem playerMovementSystem)) movementSystem = playerMovementSystem;
        else movementSystem = gameObject.AddComponent<PlayerMovementSystem>();

        if (TryGetComponent(out PlayerInteractSystem playerInteractSystem)) interactSystem = playerInteractSystem;
        else interactSystem = gameObject.AddComponent<PlayerInteractSystem>();

    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
    
        Gizmos.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * 2); // Vẽ tia (giống Vector3)

    }

}


public class NPC : Character
{
    private void Awake()
    {


/*        characterController = gameObject.GetComponent<CharacterController>();

        movementSystem = gameObject.AddComponent<PlayerMovementSystem>();

        interactSystem = gameObject.AddComponent<PlayerInteractSystem>();*/

    }
}

public abstract class Character : ValidatedMonoBehaviour
{
    #region References
    [Header("Character References")]
    [SerializeField, Anywhere] public InputReader inputReader;

    [SerializeField] public ICharacterMovement movementSystem;

    [SerializeField] public ICharacterInteract interactSystem;

/*    [SerializeField] public List<PickupPosition> pickupPosition;*/
    #endregion

}



/*[Serializable]
public class PickupPosition
{
    [SerializeField] public HoldingPosition holdingPosition;
    [SerializeField] public Transform _position;

}*/