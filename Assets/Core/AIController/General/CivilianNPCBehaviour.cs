using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class CivilianNPCBehaviour : BaseNPCBehaviour
{
    private static readonly int Yell = Animator.StringToHash("Yell");

    [Header("Call For Help")]
    [SerializeField] 
    private AudioSource _helpCallAudioSource;
    [SerializeField] 
    private AudioClip _helpCallClip;
    [SerializeField] 
    private float _helpCallFirstWait = 0.5f;
    [SerializeField] 
    private float _helpCallCooldown;
    [SerializeField] 
    private int _maxCallForHelp;
    
    public CivilianNPCData civilianNpcData => npcData as CivilianNPCData;
    public int CurrentMoney { get; private set; }
    private float _lastDropTime = Mathf.NegativeInfinity;
    public bool IsCallingForHelp { get; set; }
    private Coroutine helpCallRoutine;

    private void Awake()
    {
        if (civilianNpcData == null)
        {
            Debug.LogError($"[{nameof(DealerNPCBehaviour)}] NPCData {nameof(npcData)} is not of type {nameof(SellerNPCData)}");
        }
        
        RefillMoney();
    }

    public void LoseMoney(int amount)
    {
        CurrentMoney = Math.Max(0, CurrentMoney - amount);
        _lastDropTime = Time.time;
    }
    
    public void CheckRefillMoney()
    {
        if (Time.time >= _lastDropTime + civilianNpcData.refillMoneyCooldown)
        {
            RefillMoney();
        }
    }

    private void RefillMoney()
    {
        CurrentMoney = Random.Range(civilianNpcData.minTotalMoney, civilianNpcData.maxTotalMoney);
    }

    public void StartHelpCallSoundLoop()
    {
        StopHelpCallSoundLoop();
        helpCallRoutine = StartCoroutine(HelpCallSoundLoop());
    }

    public void StopHelpCallSoundLoop()
    {
        if (helpCallRoutine != null)
        {
            StopCoroutine(helpCallRoutine);
            helpCallRoutine = null;
        }

        if (_helpCallAudioSource.isPlaying)
        {
            _helpCallAudioSource.Stop();
        }
    }

    private IEnumerator HelpCallSoundLoop()
    {
        yield return new WaitForSeconds(_helpCallFirstWait);

        int plays = 0;
        while (IsCallingForHelp && plays < _maxCallForHelp)
        {
            if (_helpCallAudioSource != null && _helpCallClip != null)
            {
                animator.SetTrigger(Yell);
                _helpCallAudioSource.PlayOneShot(_helpCallClip);
            }

            plays++;
            yield return new WaitForSeconds(_helpCallCooldown);
        }
    }

}