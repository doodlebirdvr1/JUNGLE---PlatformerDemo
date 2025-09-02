using System.Collections.Generic;
using UnityEngine;


public class Effect : MonoBehaviour
{
    [SerializeField]
    protected List<ParticleSystem> _particles;
    //use audio manager with pooling if there's too many to avoid performance hit
    [SerializeField]
    private List<AudioSource> _audioSources;

    public virtual void Initialize()
    {
        Play();
    }

    protected virtual void Play()
    {
        foreach (ParticleSystem particle in _particles)
        {
            particle.Play();
        }

        foreach (AudioSource audioSource in _audioSources)
        {
            audioSource.Play();
        }
    }

    public virtual void Stop()
    {
        foreach (ParticleSystem particle in _particles)
        {
            particle.Stop();
        }

        foreach (AudioSource audioSource in _audioSources)
        {
            audioSource.Stop();
        }
    }
}
