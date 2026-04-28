using UnityEngine;

namespace Game.Player.FX.Audio { }
public sealed class HitGroundAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] hitGrassClips;
    [SerializeField] private AudioClip[] hitRockClips;

    private void OnEnable()
    {
        PlayerEvents.OnHitGround += OnHitGround;
    }

    private void OnDisable()
    {
        PlayerEvents.OnHitGround -= OnHitGround;
    }

    private void OnHitGround(GroundType groundType)
    {
        if (audioSource == null || hitGrassClips.Length < 1 || hitRockClips.Length < 1)
            return;

        AudioClip clip = null;

        if (groundType == GroundType.Grass)
            clip = hitGrassClips[Random.Range(0, hitGrassClips.Length)];
        else if (groundType == GroundType.Rock)
            clip = hitRockClips[Random.Range(0, hitRockClips.Length)];

        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}