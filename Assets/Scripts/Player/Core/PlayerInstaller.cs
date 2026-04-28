using UnityEngine;

namespace Game.Player.Core { }
public sealed class PlayerInstaller : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private PlayerStateMachine playerStateMachine;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Rigidbody rb;

    [Header("Components")]
    [SerializeField] private Move move;
    [SerializeField] private Jump jump;
    [SerializeField] private GroundChecker groundChecker;

    private void OnValidate()
    {
        // Try get references

        // ========= References ========= //
        if (playerInput == null)
            TryGetComponent(out playerInput);
        if (playerStateMachine == null)
            TryGetComponent(out playerStateMachine);
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
        if (rb == null)
            TryGetComponent(out rb);
        // ============================== //


        // ========= Components ========= //
        if (move == null)
            TryGetComponent(out move);
        if (jump == null)
            TryGetComponent(out jump);
        if (groundChecker == null)
            TryGetComponent(out groundChecker);
        // ============================== //
    }

    private void Awake()
    {
        // Dependency Injection (DI)

        // ========= References ========= //
        if (playerStateMachine != null)
            playerStateMachine.Initialize(playerInput, move, jump, groundChecker);
        // ============================== //


        // ========= Components ========= //
        if (move != null)
            move.Initialize(playerInput, cameraTransform, rb);
        if (jump != null)
            jump.Initialize(rb);
        // ============================== //
    }
}