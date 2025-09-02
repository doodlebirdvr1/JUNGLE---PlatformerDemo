using Interactions;
using System.Collections.Generic;
using AI;
using Fusion;
using PlayerServices;
using Tools.Physics;
using UnityEngine;

namespace DamageSystem
{
    /// <summary>
    /// Testing weapons in game (to be cleaned up)
    /// </summary>
    public class MeleeWeapon : MonoBehaviour
    {
        [SerializeField]
        private NetworkGrabbable _grabbable;
        [SerializeField]
        private DetectionHandler<IDamageable> _damageableDetectionHandler;
        [SerializeField]
        private float _damage;
        [SerializeField]
        private DisplacementToVelocityConverter _displacementToVelocityConverter;
        [SerializeField] 
        private float _displacementMultipler = 1.5f;
        [SerializeField] 
        private float _yMultiplier = 1.5f;
        [SerializeField] 
        private float _minDisplacementSpeedToDetect = 2;
        [SerializeField] 
        private float _maxDisplacementSpeed = 10;
        [SerializeField]
        private List<AudioClip> _damageSFX;

        [SerializeField]
        private float _hitCooldownPerTarget = 0.25f;

        private float _lastSfxTime = -Mathf.Infinity;
        private Dictionary<IDamageable, float> _damageCooldowns = new();
        private PlayerService _playerService;

        private void Start()
        {
            _grabbable.OnGrabbed += Grabbable_OnGrabbed;
            _grabbable.OnReleased += Grabbable_OnReleased;
            _damageableDetectionHandler.OnDetected += DamageableDetectionHandler_OnDetected;
        }

        private void OnDestroy()
        {
            _grabbable.OnGrabbed -= Grabbable_OnGrabbed;
            _grabbable.OnReleased -= Grabbable_OnReleased;
            _damageableDetectionHandler.OnDetected -= DamageableDetectionHandler_OnDetected;
        }

        private void Grabbable_OnGrabbed()
        {
            //TODO: trigger only on state auth instead of for all players it will reduce performance cost by playerCount-1*frequence
            _damageableDetectionHandler.SetAutoDetection(true);
            _displacementToVelocityConverter.Activate();
        }

        private void Grabbable_OnReleased()
        {
            _damageableDetectionHandler.SetAutoDetection(false);
            _displacementToVelocityConverter.Disactivate();
        }

        private void DamageableDetectionHandler_OnDetected(IDamageable damageable)
        {
            if (!_grabbable.NetworkObject.HasStateAuthority) 
                return;

            var velocity = _displacementToVelocityConverter.GetVelocity();
            if (velocity.magnitude < _minDisplacementSpeedToDetect)
            {
                return;
            }
    
            float currentTime = Time.time;
            if (!CheckCooldownForTarget(damageable, currentTime))
            {
                return;
            }

            _damageCooldowns[damageable] = currentTime;
            CleanupCooldowns();

            RPC_PlayHitSFX(transform.position);

            var force = velocity * _displacementMultipler;
            force.y *= _yMultiplier;
            force = Vector3.ClampMagnitude(force, _maxDisplacementSpeed);

            // Send force to ragdoll IF this is likely a kill shot
            if (damageable is AIController ai)
            {
                float estimatedHealth = ai.health;
                if (estimatedHealth <= _damage)
                {
                    ai.RPC_TransmitFinalHitForce(force);
                }
            }

            if (damageable is IPushable pushable)
            {
                pushable.Impulse(force);
            }

            damageable.TakeDamage(_damage, _grabbable.NetworkObject.StateAuthority);
            
            if (_playerService == null && !GameServiceManager.TryGetService(out _playerService))
            {
                Debug.LogError("[MeleeWeapon] Could not find PlayerService to update wanted value");
                return;
            }
            
            if (damageable is IIllegalTarget illegalTarget 
                && _playerService.TryGetLocalPlayerControllable(out var playerControllable))
            {
                illegalTarget.UpdateWantedValue(playerControllable);
            }
        }

        private bool CheckCooldownForTarget(IDamageable damageable, float currentTime)
        {
            if (_damageCooldowns.TryGetValue(damageable, out float lastHitTime))
            {
                if (currentTime - lastHitTime < _hitCooldownPerTarget)
                {
                    return false;
                }
            }

            return true;
        }

        private void CleanupCooldowns()
        {
            float now = Time.time;
            List<IDamageable> expired = new();

            foreach (var pair in _damageCooldowns)
            {
                if (now - pair.Value > _hitCooldownPerTarget * 2f)
                {
                    expired.Add(pair.Key);
                }
            }

            foreach (var target in expired)
            {
                _damageCooldowns.Remove(target);
            }
        }

        private AudioClip GetRandomSound()
        {
            return _damageSFX[Random.Range(0, _damageSFX.Count)];
        }
        
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_PlayHitSFX(Vector3 position)
        {
            if (SFXPlayer.Instance != null)
            {
                SFXPlayer.Instance.Play3D(GetRandomSound(), position);
            }
        }
    }
}
