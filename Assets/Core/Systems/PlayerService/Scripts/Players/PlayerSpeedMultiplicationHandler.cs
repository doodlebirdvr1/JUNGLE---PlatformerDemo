using Core.Locomotion;
using PlayerServices.Players;
using System;
using System.Collections;
using System.Collections.Generic;
using Core.Scripts.Core.Locomotion;
using UnityEngine;
using Vehicle;

public class PlayerSpeedMultiplicationHandler : MonoBehaviour
{
    [SerializeField]
    private Player locomotion;

    [SerializeField] 
    private HybridLocomotion _hybridLocomotion;
    
    [SerializeField]
    private Driver _driver;
    private float _slowDuration = 0;
    private float _disableDuration = 0;
    private Coroutine _disableCoroutine = null;
    private Coroutine _slowCoroutine = null;
    private Action OnDisableEffectEnded = null;

    public void ApplySpeedMultiplier(float multiplier, float slowDuration)
    {
        _slowDuration = slowDuration;
        if (_slowCoroutine == null)
        {
            _slowCoroutine = StartCoroutine(SlowEffect());
        }

        locomotion.SetSpeedMultiplier(multiplier);
    }

    public void DisableMovement(float disableDuration, Action OnEffectEnded = null)
    {
        _disableDuration = disableDuration;
        OnDisableEffectEnded += OnEffectEnded;
        _driver.Tease();

        if (_disableCoroutine == null)
        {
            _disableCoroutine = StartCoroutine(DisableEffect());
        }

        locomotion.DisableGorillaMovement(true);
        _hybridLocomotion.ModifyMovementSpeed(0, disableDuration);
    }

    private IEnumerator SlowEffect()
    {
        WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();

        while (_slowDuration > 0)
        {
            yield return waitForEndOfFrame;
            _slowDuration -= Time.deltaTime;
        }
        _slowCoroutine = null;
        ResetMultiplier();
    }

    private IEnumerator DisableEffect()
    {
        WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();

        while (_disableDuration > 0)
        {
            yield return waitForEndOfFrame;
            _disableDuration -= Time.deltaTime;
        }
        _disableCoroutine = null;
        OnDisableEffectEnded?.Invoke();
        OnDisableEffectEnded = null;
        EnableMovementPlayer();
    }
    private void ResetMultiplier()
    {
        locomotion.SetSpeedMultiplier(1);
    }

    private void EnableMovementPlayer()
    {
        _driver.Untease();
        locomotion.DisableGorillaMovement(false);
    }
}
