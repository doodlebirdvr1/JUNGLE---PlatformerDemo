using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(Collider))]
public class CollisionSoundPlayer : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] 
    private AudioClip[] _collisionSounds;
    [SerializeField] 
    private float _minImpactForce = 1f;
    [SerializeField] 
    private float _cooldown = 0.1f;
    [SerializeField] 
    private bool _randomizePitch = false;
    [SerializeField] 
    private Vector2 _pitchRange = new Vector2(0.95f, 1.05f);

    [Header("Collision Filter")]
    [Tooltip("Only collisions with objects in these layers will trigger sounds.")]
    [SerializeField] private LayerMask collisionLayers = ~0;

    private AudioSource _audioSource;
    private float _lastPlayTime;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.spatialBlend = 1f;
        _audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude < _minImpactForce) return;
        if (((1 << collision.gameObject.layer) & collisionLayers) == 0) return;
        if (Time.time - _lastPlayTime < _cooldown) return;

        PlayCollisionSound();
        _lastPlayTime = Time.time;
    }

    private void PlayCollisionSound()
    {
        if (_collisionSounds == null || _collisionSounds.Length == 0) 
            return;

        int index = Random.Range(0, _collisionSounds.Length);
        AudioClip selectedClip = _collisionSounds[index];
        if (_randomizePitch)
        { 
            _audioSource.pitch = Random.Range(_pitchRange.x, _pitchRange.y);
        }
        else
        {
            _audioSource.pitch = 1f;
        }

        _audioSource.PlayOneShot(selectedClip);
    }
}