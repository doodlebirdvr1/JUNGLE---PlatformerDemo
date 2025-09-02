using NaughtyAttributes;
using UnityEngine;

public class AudioSourcePlayer : MonoBehaviour 
{
    [SerializeField]
    private bool _useRandomPitch = false;

    [Header("Settings")]
    [SerializeField]
    private bool _playOnStart = false;
    [SerializeField]
    private bool _loopPlay = false;
    
    [Header("Timing")]
    [SerializeField, Tooltip("Minimum time between sound plays (in seconds)")]
    private float _playInterval = 0.2f;
    
    [SerializeField, Tooltip("The audio clip to play")]
    private AudioClip _audioClip;

    [ShowIf("_useRandomPitch")]
    [SerializeField]
    private float _minPitch = 0.9f;

    [ShowIf("_useRandomPitch")]
    [SerializeField]
    private float _maxPitch = 1.1f;

    private AudioSource _audioSource;
    private float _targetPlayedTime = 0;
    private float _soundDuration = 0f;

    private void Start()
    {
        InitializeAudioSource();
        if (_playOnStart) PlaySound();
    }

    private void InitializeAudioSource()
    {
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            Debug.LogError("AudioSource component is missing on " + gameObject.name);
            return;
        }

        _audioSource.loop = _loopPlay;
        if (_audioClip != null)
        {
            _audioSource.clip = _audioClip;
            _soundDuration = _audioClip.length;
            
            // Ensure interval is at least as long as the sound duration
            if (_playInterval < _soundDuration)
            {
                _playInterval = _soundDuration;
                Debug.LogWarning($"Play interval adjusted to {_soundDuration} seconds to match sound duration on {gameObject.name}");
            }
        }
    }

    [Button]
    public void PlaySound()
    {
        if (_audioSource == null)
        {
            Debug.LogError("AudioSource is not initialized on " + gameObject.name);
            return;
        }

        if (_useRandomPitch)
        {
            _audioSource.pitch = UseRandomValue(_minPitch, _maxPitch);
        }
        _audioSource.Play();
    }

    public void StopSound()
    {
        if (_audioSource != null)
        {
            _audioSource.Stop();
        }
    }

    public void PlaySound(string soundName)
    {
        // If you need to play different sounds by name, implement the logic here
        Debug.LogWarning("PlaySound(string) is not implemented. Use PlaySound() instead.");
        PlaySound();
    }

    private float UseRandomValue(float min, float max)
    {
        return Random.Range(min, max);
    }

    public void TryPlaySound()
    {
        if (Time.time >= _targetPlayedTime || _targetPlayedTime == 0)
        {
            _targetPlayedTime = Time.time + _playInterval;
            PlaySound();
        }
    }

    // Helper method to get the current sound duration
    public float GetSoundDuration()
    {
        return _soundDuration;
    }
}

