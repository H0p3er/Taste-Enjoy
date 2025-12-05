using UnityEngine;

public class JumpHandler : MonoBehaviour
{
    [SerializeField] MovementAnimation _movementAnimation;
    [SerializeField] CharacterController _characterController;
    [SerializeField] InputReader _inputReader;
    private void Awake()
    {
        _movementAnimation = gameObject.AddComponent<MovementAnimation>();
        if (TryGetComponent(out CharacterController characterController)) _characterController = characterController;
    }

    [Header("Player Grounded")]

    [Tooltip("The height the player can jump")]
    [SerializeField] float _jumpHeight = 1.2f;

    [Tooltip("Gravity")]
    [SerializeField] float _gravity = Physics.gravity.y;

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

    private float _terminalVelocity = 53.0f;
    public float _verticalVelocity;

    // timeout deltatime
    private float _jumpTimeoutDelta;
    private float _fallTimeoutDelta;


    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }

    private void Update()
    {
        GroundCheck();
        DefaultGravity();
    }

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
                _verticalVelocity += _gravity * Time.deltaTime;
            }
        }

        _characterController.Move(new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
    }

    void DefaultGravity()
    {
        if (!_isGrounded) _characterController.Move(new Vector3(0.0f, _gravity, 0.0f) * Time.deltaTime);
    }

    public void OnJump(bool isJump)
    {
        if (_isGrounded && isJump)
        {
            
        }
    }

    void GroundCheck()
    {
        // set sphere position, with offset
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - _groundedOffset,
            transform.position.z);
        _isGrounded = Physics.CheckSphere(spherePosition, _groundedRadius, _groundLayers,
            QueryTriggerInteraction.Ignore);

    }
}


