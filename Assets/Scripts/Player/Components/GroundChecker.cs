using UnityEngine;

namespace Game.Player.Components { }
public sealed class GroundChecker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform checkerPivot;

    [Header("Config")]
    [SerializeField] private float groundCheckRadius = 0.08f;
    [SerializeField] private LayerMask groundLayer;

    public bool IsGrounded { get; private set; }

    // Tags
    private const string
        GRASS = "Ground/Grass",
        ROCK = "Ground/Rock";

    private GroundType _currentGroundType = GroundType.Rock;
    private readonly Collider[] _hits = new Collider[1];
    private bool _wasGrounded;

    private void OnDrawGizmos()
    {
        if (checkerPivot == null) return;

        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(checkerPivot.position, groundCheckRadius);
    }

    private void FixedUpdate()
    {
        Resolve();
    }

    private void Resolve()
    {
        if (checkerPivot == null)
        {
            _wasGrounded = IsGrounded;
            IsGrounded = false;
            return;
        }

        int hitCount = Physics.OverlapSphereNonAlloc(
            checkerPivot.position,
            groundCheckRadius,
            _hits,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        bool isGroundedNow = hitCount > 0;
        bool justLanded = !_wasGrounded && isGroundedNow;

        if (isGroundedNow)
            DefineType(_hits[0].tag);

        if (justLanded)
            PlayerEvents.OnHitGround?.Invoke(_currentGroundType);

        IsGrounded = isGroundedNow;
        _wasGrounded = IsGrounded;
    }

    private void DefineType(string tag)
    {
        switch (tag)
        {
            case GRASS:
                _currentGroundType = GroundType.Grass;
                break;
            case ROCK:
                _currentGroundType = GroundType.Rock;
                break;
        }
    }
}