using Fusion;
using Interactions.Detectors;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WantedSystem;

namespace AI.Weapons
{
    public class Taser : Weapon
    {
        [SerializeField]
        [Tooltip("Projectile speed shot from the taser")]
        private float _projectileSpeed;
        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Speed multiplier applied upon successful hit")]
        private float _playerSpeedMultiplier = 0;
        [SerializeField]
        [Tooltip("duration of the speed multiplier effect")]
        private float _effectDuration = 1;

        [Header("Dependencies")]
        [SerializeField]
        private NetworkObject _networkObject;
        [SerializeField]
        private PoliceTargetDetectionHandler _detectionHandler;
        [SerializeField]
        private LineOfSightDetector _lineOfSightDetector;
        [SerializeField]
        [Tooltip("Temporarily not used, check the PlayerAuthPoliceShootingHandler script for projectile")]
        private Projectile _projectilePrefab;
        private float range => _lineOfSightDetector.range;
        private Vector3 direction;

        public override void Initialize()
        {
            //nothing to initialize
        }

        public override bool TryTriggerActivation()
        {
            if (isReady && _detectionHandler.TryDetect(out IPoliceTarget policeTarget) && policeTarget is IWanted wanted && wanted.meterLevel > IWanted.MIN_WANTED_LEVEL)
            {
                policeTarget.ShootYourself(transform.position, _projectileSpeed, range, _effectDuration, _lineOfSightDetector.interactionLayerMask);
                StartCooldown();
            }

            return isReady;
        }
    }
}