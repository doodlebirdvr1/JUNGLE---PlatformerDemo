using System;
using System.Collections;
using System.Collections.Generic;
using AI;
using AI.Sensors;
using DamageSystem;
using Fusion;
using Interactions;
using NaughtyAttributes;
using PlayerServices;
using PlayerServices.Players;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class NPCPoliceRequestHandler : MonoBehaviour
{
    [SerializeField]
    private DetectionHandler<CopAIController> _callForHelpDetectionHandler;
    [SerializeField]
    private WantedDetectionHandler _aggressorDetectionHandler;
    [SerializeField]
    private DetectionHandler<CopAIController> _copCloseDetectionHandler;
    [SerializeField]
    private BaseNPCBehaviour _baseNPC;
    [SerializeField]
    private float _potentialPositionRange = 2;
    [SerializeField]
    private float _additionalMemoryLife = 20;

    private Dictionary<PlayerRef, int> _wantedValueChange = new Dictionary<PlayerRef, int>();

    public Action OnCopCloseDetected;
    private PlayerService _playerService;

    private void Start()
    {
        _baseNPC.OnResponseChosen += OnResponseChosen;
        _copCloseDetectionHandler.OnDetected += CopCloseDetected;

        if (GameServiceManager.TryGetService(out _playerService, OnServiceFound))
        {
            OnServiceFound(_playerService);
        }
    }

    private void OnDestroy()
    {
        _baseNPC.OnResponseChosen -= OnResponseChosen;
        _copCloseDetectionHandler.OnDetected -= CopCloseDetected;
    }

    private void OnServiceFound(IService service)
    {
        if (service is PlayerService playerService)
        {
            _playerService = playerService;
        }
    }

    private void OnResponseChosen(NPCResponseType responseType, PlayerRef player)
    {
        switch (responseType)
        {
            case NPCResponseType.Negative:
                {
                    CallNearestPoliceOfficer(player);
                    break;
                }
        }
    }

    public void CallNearestPoliceOfficer(PlayerRef aggressor)
    {
        if (_callForHelpDetectionHandler.TryDetect(out CopAIController nearestPoliceOfficer))
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, _potentialPositionRange, NavMesh.AllAreas))
            {
                nearestPoliceOfficer.RequestSupport(hit.position, _additionalMemoryLife);
            }
        }

        _copCloseDetectionHandler.SetAutoDetection(true);

        if (aggressor != PlayerRef.None)
        {
            StartCoroutine(DetectAggressor(aggressor));
        }
    }

    private void CopCloseDetected(CopAIController copAI)
    {
        _copCloseDetectionHandler.SetAutoDetection(false);
        OnCopCloseDetected?.Invoke();
    }

    private IEnumerator DetectAggressor(PlayerRef playerRef)
    {
        while (_aggressorDetectionHandler.TryDetectSpecificCharacter(playerRef, out Character _))
        {
            yield return new WaitForSeconds(1);
        }

        ReduceWantedLevel(playerRef);
    }

    private void ReduceWantedLevel(PlayerRef aggressor)
    {
        if (!GameServiceManager.TryGetService(out PlayerService playerService))
            return;

        if (playerService.TryGetPlayerControllable(aggressor, out PlayerControllable playerControllable))
        {
            playerControllable.UpdateWantedValue(-1);
            if (_wantedValueChange.ContainsKey(aggressor))
                _wantedValueChange[aggressor]--;
        }
    }

    [Button]
    private void TestRequest()
    {
        CallNearestPoliceOfficer(PlayerRef.None);
    }

    public void UpdateWantedValue(PlayerRef playerRef, int value)
    {
        if (!GameServiceManager.TryGetService(out PlayerService playerService))
            return;

        if (playerService.TryGetPlayerControllable(playerRef, out var playerControllable))
        {
            playerControllable.UpdateWantedValue(value);
        }

        if (_wantedValueChange.ContainsKey(playerRef))
        {
            _wantedValueChange[playerRef] += value;
        }
        else
        {
            _wantedValueChange[playerRef] = value;
        }
    }

    public void ResetWantedValues()
    {
        if (_playerService == null)
        {
            return;
        }


        foreach ((PlayerRef playerRef, int value) in _wantedValueChange)
        {
            _playerService.TryGetPlayerControllable(playerRef, out PlayerControllable playerControllable);
            playerControllable.wantedUpdateHandler.UpdateMeterInSeconds(-value, 5f);
        }

        _wantedValueChange.Clear();
    }
}
