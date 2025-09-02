using Core.Locomotion;
using LocationServices;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Teleportation
{
    public class PlayerTeleportationHandler : MonoBehaviour, ITeleportationHandler
    {
        [SerializeField]
        private Player _player;
        private Coroutine _delayedTeleport;
        private Action _delyedTeleportationCallback;
        /// <summary>
        /// Teleport after a delay, one delay teleport can happen at a time
        /// </summary>
        /// <param name="delay">delay the teleportation by seconds</param>
        /// <param name="position">position to go to</param>
        /// <param name="callback">is called even on failure to teleportation, overriding the teleport request will trigger an immediate callbback before replacing with the new request</param>

        public void DelayedTeleport(float delay, Vector3 position, Action callback = null)
        {
            if (_delayedTeleport != null)
            {
                _delyedTeleportationCallback?.Invoke();
                StopCoroutine(_delayedTeleport);
                _delayedTeleport = null;
            }

            _delyedTeleportationCallback = callback;
            _delayedTeleport = StartCoroutine(DelayTeleport(delay, position));
        }

        public void Teleport(Vector3 position)
        {
            _player.transform.position = position;
            _player.InitializeValues();
        }

        private IEnumerator DelayTeleport(float delay, Vector3 position)
        {
            yield return new WaitForSeconds(delay);
            Teleport(position);
            _delyedTeleportationCallback?.Invoke();
            _delayedTeleport = null;
            _delyedTeleportationCallback = null;
        }

        [Button]
        public void TestTeleport()
        {
            if (GameServiceManager.TryGetService(out LocationFinderService locationService) && locationService.TryGetLocation(LocationID.PoliceStation, out Location Location))
            {
                Teleport(Location.GetPosition());

            }

        }
    }
}