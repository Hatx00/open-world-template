using UnityEngine;

namespace Game.Player.Components { }
public sealed class Move : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float deadzone = 0.1f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8.5f;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float turnSpeedDeg = 720f;

    private Vector3 _desiredPlanarVelocity;
    private Vector3 _currentPlanarVelocity;
    private Vector3 _desiredFacing;

    private PlayerInput _playerInput;
    private Transform _cameraTransform;
    private Rigidbody _rb;

    public void Initialize(PlayerInput playerInput, Transform cameraTransform, Rigidbody rb)
    {
        _playerInput = playerInput;
        _cameraTransform = cameraTransform;
        _rb = rb;
    }

    public void Tick()
    {
        HandleInput();
    }

    public void PhysicsTick(float deltaTime)
    {
        ApplyMovement(deltaTime);
    }

    private void HandleInput()
    {
        if (_playerInput == null || _cameraTransform == null)
            return;

        Vector2 moveInput = _playerInput.MoveInput;
        float moveMagnitude = moveInput.magnitude;
        bool hasMove = moveMagnitude >= deadzone;
        bool isSprinting = _playerInput.SprintPressed && hasMove;

        float targetSpeed = 0f;

        if (hasMove)
            targetSpeed = isSprinting ? sprintSpeed : runSpeed;

        Vector3 forward = _cameraTransform.forward;
        Vector3 right = _cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = right * moveInput.x + forward * moveInput.y;

        if (moveDirection.sqrMagnitude > 0.0001f)
            moveDirection.Normalize();
        else
            moveDirection = Vector3.zero;

        _desiredPlanarVelocity = moveDirection * targetSpeed;
        _desiredFacing = moveDirection;
    }

    private void ApplyMovement(float deltaTime)
    {
        if (_rb == null) return;

        _currentPlanarVelocity = Vector3.MoveTowards(
            _currentPlanarVelocity,
            _desiredPlanarVelocity,
            acceleration * deltaTime
        );

        Vector3 velocity = _rb.linearVelocity;
        velocity.x = _currentPlanarVelocity.x;
        velocity.z = _currentPlanarVelocity.z;
        _rb.linearVelocity = velocity;

        if (_desiredFacing.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(_desiredFacing, Vector3.up);
            Quaternion newRotation = Quaternion.RotateTowards(
                _rb.rotation,
                targetRotation,
                turnSpeedDeg * deltaTime
            );

            _rb.MoveRotation(newRotation);
        }
    }
}