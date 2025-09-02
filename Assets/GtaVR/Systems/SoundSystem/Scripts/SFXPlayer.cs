using System.Collections.Generic;
using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    public static SFXPlayer Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private int prewarmCount = 10;
    [SerializeField] private PooledAudioPlayer pooledAudioPlayerPrefab;

    private readonly Queue<PooledAudioPlayer> _pool = new();
    private Transform _poolContainer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (pooledAudioPlayerPrefab == null)
        {
            Debug.LogError("SFXPlayer is missing a reference to the pooledAudioPlayerPrefab.");
            return;
        }

        _poolContainer = new GameObject("SFXPlayer Pool").transform;
        _poolContainer.SetParent(transform);

        Prewarm(prewarmCount);
    }

    private void Prewarm(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var player = CreateNewPlayer();
            Recycle(player);
        }
    }

    private PooledAudioPlayer CreateNewPlayer()
    {
        var player = Instantiate(pooledAudioPlayerPrefab, _poolContainer);
        player.ResetState();
        return player;
    }

    public void Recycle(PooledAudioPlayer player)
    {
        player.ResetState();
        _pool.Enqueue(player);
    }

    private PooledAudioPlayer GetFromPool()
    {
        return _pool.Count > 0 ? _pool.Dequeue() : CreateNewPlayer();
    }

    public void Play2D(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        var player = GetFromPool();
        player.Play(clip, Vector3.zero, volume, pitch, spatialBlend: 0f);
    }

    public void Play3D(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f)
    {
        var player = GetFromPool();
        player.Play(clip, position, volume, pitch, spatialBlend: 1f);
    }
}