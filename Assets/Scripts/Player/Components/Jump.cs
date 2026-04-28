using UnityEngine;

namespace Game.Player.Components { }
public sealed class Jump : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float jumpForce = 5f;

    private Rigidbody _rb;

    public void Initialize(Rigidbody rb)
    {
        _rb = rb;
    }

    public void ExecuteJump()
    {
        if (_rb == null) return;

        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
        _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        PlayerEvents.OnJump?.Invoke();
    }
}