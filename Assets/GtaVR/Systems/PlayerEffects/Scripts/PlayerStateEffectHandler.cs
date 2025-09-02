using AI;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStateEffectHandler : MonoBehaviour
{
    [SerializeField]
    private PlayerControllable _playerControllable;
    [SerializeField]
    private List<PlayerStateEffectPair> _stateEffectPair = new List<PlayerStateEffectPair>();

    // Start is called before the first frame update
    void Start()
    {
        _playerControllable.OnStateChanged += Controller_OnStateChanged;
    }

    private void OnDestroy()
    {
        _playerControllable.OnStateChanged -= Controller_OnStateChanged;
    }

    private void Controller_OnStateChanged(PlayerState state)
    {
        PlayerStateEffectPair stateEffectPair = _stateEffectPair.Find(effect => effect.State == state);
        ClearAll();
        if (stateEffectPair != null)
        {
            stateEffectPair.effect.Initialize();
        }
    }

    private void ClearAll()
    {
        foreach (PlayerStateEffectPair pair in _stateEffectPair)
        {
            pair.effect.Stop();
        }
    }
}