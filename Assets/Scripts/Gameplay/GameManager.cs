using UnityEngine;

namespace Game.Gameplay { }
public sealed class GameManager : MonoBehaviour
{
    [Header("On Start")]
    [SerializeField] private bool hideCursor;

    private void Start()
    {
        if (hideCursor)
            Cursor.lockState = CursorLockMode.Locked;
        else
            Cursor.lockState = CursorLockMode.None;

        Cursor.visible = hideCursor;
    }
}