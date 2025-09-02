using UnityEngine;

/// <summary>
/// A pooled audio player that plays a clip and returns itself to the SFXPlayer after it's done.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class PooledAudioPlayer : MonoBehaviour
{
    private AudioSource _source;
    private float _remainingTime;
    private bool _isPlaying = false;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.loop = false;
        gameObject.SetActive(false);
    }

    public void Play(AudioClip clip, Vector3 position, float volume, float pitch, float spatialBlend)
    {
        if (clip == null) return;

        transform.position = position;
        _source.clip = clip;
        _source.volume = volume;
        _source.pitch = pitch;
        _source.spatialBlend = spatialBlend;

        gameObject.SetActive(true);
        _source.Play();

        _remainingTime = clip.length / Mathf.Max(pitch, 0.01f);
        _isPlaying = true;
    }

    private void Update()
    {
        if (!_isPlaying)
            return;

        _remainingTime -= Time.deltaTime;
        if (_remainingTime <= 0f)
        {
            ReturnToPool();
        }
    }

    public void ReturnToPool()
    {
        _isPlaying = false;
        _source.Stop();
        _source.clip = null;
        gameObject.SetActive(false);
        SFXPlayer.Instance.Recycle(this);
    }

    public void ResetState()
    {
        _isPlaying = false;
        _source.Stop();
        _source.clip = null;
        gameObject.SetActive(false);
    }
}