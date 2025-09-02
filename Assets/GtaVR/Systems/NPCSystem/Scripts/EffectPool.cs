using System.Collections.Generic;
using UnityEngine;

public class EffectPool : MonoBehaviour
{
    public static EffectPool Instance { get; private set; }

    [System.Serializable]
    public class PooledEffect
    {
        public Effect prefab;
        public int initialSize = 10;
    }

    [SerializeField]
    private List<PooledEffect> _prefabsToPrewarm;

    private readonly Dictionary<Effect, Queue<Effect>> _poolDictionary = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject); // Optional: keep across scenes

        foreach (var entry in _prefabsToPrewarm)
        {
            if (!_poolDictionary.ContainsKey(entry.prefab))
                _poolDictionary[entry.prefab] = new Queue<Effect>();

            for (int i = 0; i < entry.initialSize; i++)
            {
                CreateAndEnqueue(entry.prefab);
            }
        }
    }

    private void CreateAndEnqueue(Effect prefab)
    {
        var effect = Instantiate(prefab, transform);
        effect.gameObject.SetActive(false);
        _poolDictionary[prefab].Enqueue(effect);
    }

    public Effect PlayEffect(Effect prefab, Vector3 position, float duration = 5f)
    {
        if (prefab == null)
            return null;
        
        if (!_poolDictionary.ContainsKey(prefab))
            _poolDictionary[prefab] = new Queue<Effect>();

        if (_poolDictionary[prefab].Count == 0)
            CreateAndEnqueue(prefab);

        var effect = _poolDictionary[prefab].Dequeue();
        effect.transform.position = position;
        effect.gameObject.SetActive(true);
        effect.Initialize();

        StartCoroutine(ReturnToPool(prefab, effect, duration));
        return effect;
    }

    private System.Collections.IEnumerator ReturnToPool(Effect prefab, Effect effect, float delay)
    {
        yield return new WaitForSeconds(delay);
        effect.Stop();
        effect.gameObject.SetActive(false);
        _poolDictionary[prefab].Enqueue(effect);
    }
}