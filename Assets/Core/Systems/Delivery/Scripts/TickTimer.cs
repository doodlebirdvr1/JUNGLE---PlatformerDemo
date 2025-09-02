using Interactions;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TickTimer : MonoBehaviour
{
    private float _tickRate;
    private Coroutine _ticker;
    private WaitForSeconds _waitTime;

    public delegate void TimerUpdateHandler(float timer);

    public event TimerUpdateHandler OnTimerUpdated;
    public event TimerUpdateHandler OnTimerExpired;

    public void Run(float tickRate)
    {
        Stop();
        _ticker = StartCoroutine(Tick());
        _tickRate = tickRate;
        _waitTime = new WaitForSeconds(_tickRate);
    }

    public void Stop()
    {
        if(_ticker != null)
        {
            StopCoroutine(_ticker);
            _ticker = null;
        }
    }

    /// <summary>
    /// Meant to tick at a frequency to checking every frame
    /// </summary>
    /// <returns></returns>
    private IEnumerator Tick()
    {
        while (true)
        {
            yield return _waitTime;
            OnTimerUpdated?.Invoke(_tickRate);
        }

        _ticker = null;
    }
}
