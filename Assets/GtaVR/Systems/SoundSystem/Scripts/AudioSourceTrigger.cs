using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSourcePlayer))]
public class AudioSourceTrigger : MonoBehaviour
{
    private AudioSourcePlayer _audioSourceExtension;

    [SerializeField]
    private bool _usedTimedAudio;
    private void Awake()
    {
        _audioSourceExtension = GetComponent<AudioSourcePlayer>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (_usedTimedAudio)
        {
            _audioSourceExtension.TryPlaySound();
        }
        else
        {
            _audioSourceExtension.PlaySound();
        }
        
    }
}
