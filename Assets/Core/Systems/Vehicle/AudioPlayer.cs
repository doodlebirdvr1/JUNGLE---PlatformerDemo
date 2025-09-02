using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class AudioPlayer
{
    // [SerializeField] private AudioSource audioSource;

    [SerializeField] private List<AudioClip> _audioClips = new();

    [SerializeField] private bool _randomizePitch = false;
    [SerializeField] private Vector2 _pitchRange = new Vector2(0.95f, 1.05f);

    [SerializeField] private bool _randomizeVolume = false;
    [SerializeField] private Vector2 _volumeRange = new Vector2(0.8f, 1.0f);

    [SerializeField] private bool _randomizeClip = false;


    public void Play(Vector3 pos)
    {
        if (_audioClips.Count == 0) return;


        AudioClip selectedClip = _randomizeClip
            ? _audioClips[Random.Range(0, _audioClips.Count)]
            : _audioClips[0];

        float pitch = _randomizePitch
            ? Random.Range(_pitchRange.x, _pitchRange.y)
            : _pitchRange.y;

        float volume = _randomizeVolume
             ? Random.Range(_volumeRange.x, _volumeRange.y)
             : _volumeRange.y;

        // audioSource.PlayOneShot(selectedClip);
        if (SFXPlayer.Instance != null)
            SFXPlayer.Instance.Play3D(selectedClip, pos, volume, pitch);
    }
}
