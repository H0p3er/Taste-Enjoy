using Cinemachine;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;


public partial class PlayerMovementSystem : MonoBehaviour
{
    #region Settings
    [Header("Movement")]
    [SerializeField] float _moveSpeed = 3f;
    [Tooltip("Acceleration and deceleration")]
    [SerializeField] float _mouseSensivity = 1f;
    [Header("Mouse Cursor Settings")]
    private bool _lookCursor = true;
    #endregion

    #region References
    [SerializeField] CharacterController _characterController;
    [SerializeField] InputReader _inputReader;
    [SerializeField] public Player player;

    [Header("Cinemachine and camera")]
    [SerializeField] CinemachinePOV _cinemachinePOV;
    [SerializeField] CinemachineVirtualCamera _virtualCamera;
    #endregion

    private void Awake()
    {

        if (TryGetComponent<Player>(out Player instance))
        {
            player = instance;
            _inputReader = instance.inputReader;
            _virtualCamera = instance.virtualCamera;
            _cinemachinePOV = instance.cinemachinePOV;
        } else {
            player = gameObject.AddComponent<Player>();
            player.inputReader = _inputReader;
            player.virtualCamera = _virtualCamera;
            player.cinemachinePOV = _cinemachinePOV;
        }

        if (_cinemachinePOV == null) _cinemachinePOV = _virtualCamera.GetCinemachineComponent<CinemachinePOV>();

        if (TryGetComponent(out CharacterController characterController)) _characterController = characterController;
    }

    // Update is called once per frame
    void Update()
    {
        JumpAndGravity();
        GroundCheck();
        if (_lookCursor)
        {
            OnLook();
        }
        OnMove();
    }

    #region Constant
    const float ZeroF = 0f;
    #endregion
}


public partial class PlayerMovementSystem : ICharacterMovement
{
    public void OnMove()
    {
        if (_inputReader.MoveDirection.sqrMagnitude > ZeroF)
        {
            var horizontalMovement = Quaternion.Euler(0f, _cinemachinePOV.m_HorizontalAxis.Value, 0f) * new Vector3(_inputReader.MoveDirection.x, 0f, _inputReader.MoveDirection.y).normalized;
            var adjustMovement = horizontalMovement * (_moveSpeed * Time.deltaTime);
            _characterController.Move(adjustMovement);
        }
    }
    void OnLook()
    {
        // if there is an input
        if (_inputReader.LookDirection.sqrMagnitude >= 0)
        {
            Vector3 _cinemachineTarget = _mouseSensivity * Time.deltaTime * _inputReader.LookDirection;
            _cinemachinePOV.m_VerticalAxis.Value += -_cinemachineTarget.y;
            _cinemachinePOV.m_HorizontalAxis.Value += _cinemachineTarget.x;
            transform.rotation = Quaternion.Euler(0f, _cinemachinePOV.m_HorizontalAxis.Value, 0f);
        }
    }
}



public partial class PlayerMovementSystem
{
    [SerializeField] float _sprintSpeed = 6f;
    /*    [SerializeField] float _speedChangeRate = 10.0f;*/
    [SerializeField] float _currentVelocity;
    [SerializeField] float _verticalRotationVelocity;
    [SerializeField] float _horizontalRotationVelocity;
    [SerializeField] float _rotationVelocity;
    [SerializeField] float _currentSpeed;
    void OnSprint(bool isSprinting) => _currentSpeed = !isSprinting ? _sprintSpeed : _moveSpeed;
}





public partial class PlayerMovementSystem{

    private float _terminalVelocity = 53.0f;
    public float _verticalVelocity;

    [Header("Player Grounded")]
    [Tooltip("The height the player can jump")]
    [SerializeField] float _jumpHeight = 1.2f;
    [Tooltip("Gravity")]
    [SerializeField] float gravity = Physics.gravity.y;
    [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
    [SerializeField] bool _isGrounded = true;
    [Tooltip("Useful for rough ground")]
    [SerializeField] float _groundedOffset = -0.14f;
    [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
    [SerializeField] float _groundedRadius = 0.5f;
    [Tooltip("What layers the character uses as ground")]
    [SerializeField] LayerMask _groundLayers;
    /*    [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
        [SerializeField] float _jumpTimeout = 0.5f;
        [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
        [SerializeField] float _fallTimeout = 0.15f;
       [Tooltip("Character Animation change time")]
        [SerializeField] float _smoothTime = 0.2f;*/


    // timeout deltatime
    private float _jumpTimeoutDelta;
    private float _fallTimeoutDelta;

    public void JumpAndGravity()
    {
        if (_isGrounded)
        {
            // stop our velocity dropping infinitely when grounded
            if (_verticalVelocity < 0.0f)
            {
                _verticalVelocity = -2f;
            }
        }
        else
        {
            // apply gravity over time if under terminal (multiply by delta time twice to linearly speed up over time)
            if (_verticalVelocity < _terminalVelocity)
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }
        }

        _characterController.Move(new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
    }


    void GroundCheck()
    {
        // set sphere position, with offset
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - _groundedOffset,
            transform.position.z);
        _isGrounded = Physics.CheckSphere(spherePosition, _groundedRadius, _groundLayers,
            QueryTriggerInteraction.Ignore);

    }


    /*    [SerializeField] float _cinemachineTargetYaw;*/
    [Tooltip("How far in degrees can you move the camera up")]
    [SerializeField] float _topClamp = 80.0f;
    [Tooltip("How far in degrees can you move the camera down")]
    [SerializeField] float _bottomClamp = -80.0f;


    private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

}

public class MoveHandler : MonoBehaviour
{

}

public interface ICharacterMovement
{
    public BodyLayer BodyLayer => BodyLayer.LowerBody;
    void OnMove() { }
    void OnLook() { }
}


public enum CharacterMoveState
{
    Standing = 0,
    Waking = 1,
    Crouching = 2,
    
}


