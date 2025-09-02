using UnityEngine;

public class CarAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _runningAudioSource;

    [Range(0.0f, 1.0f)]
    [SerializeField] private float _runningMaxVolume = 1f;
    [Range(0.0f, 1.0f)]
    [SerializeField] private float _runningMinVolume = .5f;
    [Range(0.0f, 3.0f)]
    [SerializeField] private float _runningMaxPitch = 1f;
    [Range(0.0f, 3.0f)]
    [SerializeField] private float _runningMinPitch = .1f;

    [SerializeField] private float _volumeSmoothSpeed = 5f;
    [SerializeField] private float _pitchSmoothSpeed = 5f;

    private float _targetVolume;
    private float _targetPitch;

    private void Update()
    {
        _runningAudioSource.volume = Mathf.Lerp(_runningAudioSource.volume, _targetVolume, Time.deltaTime * _volumeSmoothSpeed);
        _runningAudioSource.pitch = Mathf.Lerp(_runningAudioSource.pitch, _targetPitch, Time.deltaTime * _pitchSmoothSpeed);
    }

    public void UpdateTorque(float torqueFactor)
    {
        _targetPitch = Mathf.Lerp(_runningMinPitch, _runningMaxPitch, torqueFactor);
        _targetVolume = Mathf.Lerp(_runningMinVolume, _runningMaxVolume, torqueFactor);
    }
}