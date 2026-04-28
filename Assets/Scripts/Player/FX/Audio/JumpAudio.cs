using UnityEngine;

namespace Game.Player.FX.Audio { }
public sealed class JumpAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] clips;

    private void OnEnable()
    {
        PlayerEvents.OnJump += OnJump;
    }

    private void OnDisable()
    {
        PlayerEvents.OnJump -= OnJump;
    }

    private void OnJump()
    {
        if (audioSource == null || clips.Length < 1)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];

        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}