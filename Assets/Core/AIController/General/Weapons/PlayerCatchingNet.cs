using AI;
using DamageSystem;
using LocationServices;
using PlayerServices;
using PlayerServices.Players;
using System.Collections;
using Teleportation;
using UnityEngine;

namespace AI.Weapons
{
    public class PlayerCatchingNet : Weapon
    {
        [SerializeField]
        private DamageableDetectionHandler _detectionHandler;
        private LocationFinderService _locationFinderService;
        [SerializeField]
        [Range(0f, 1f)]
        private float multiplier = 1;
        [SerializeField]
        private PlayerScreenID _playerScreenID;

        public override void Initialize()
        {
            if (GameServiceManager.TryGetService(out LocationFinderService locationFinderService, OnLocationFinderFound))
            {
                OnLocationFinderFound(locationFinderService);
            }

        }

        private void OnLocationFinderFound(IService service)
        {
            _locationFinderService = service as LocationFinderService;
        }

        public override bool TryTriggerActivation()
        {
            if (isReady)
            {
                if (_detectionHandler.TryDetect(out IDamageable damageable) && damageable is PlayerControllable playerControllable && playerControllable.meterLevel > 0 && _locationFinderService != null && _locationFinderService.TryGetLocation(LocationID.PoliceStation, out Location policeStation))
                {
                    playerControllable.CatchPlayer(_playerScreenID, policeStation.GetPosition(), multiplier);
                    StartCooldown();
                    return true;
                }
            }

            return isReady;
        }
    }
}