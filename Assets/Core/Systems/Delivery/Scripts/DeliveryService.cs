using MissionSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DeliverySystem
{
    public class DeliveryService : MonoBehaviour, IService, IMission
    {
        private List<DeliveryReceiver> receivers = new List<DeliveryReceiver>();
        public bool isInProgress = false;

        private void Awake()
        {
            GameServiceManager.RegisterService(this);
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }

        public void Register(DeliveryReceiver receiver)
        {
            receivers.Add(receiver);
        }

        public void Unregister(DeliveryReceiver receiver)
        {
            receivers.Remove(receiver);
        }

        public bool TryGetDeliveryReceiver(out DeliveryReceiver receiver)
        {
            if (receivers.Count == 0 || !IsValid())
            {
                receiver = null;
                return false;
            }

            int index = Random.Range(0, receivers.Count);
            receiver = receivers[index];
            return true;
        }

        #region IMission

        public void StartMission()
        {
            isInProgress = true;
        }

        public void EndMission()
        {
            isInProgress = false;
        }

        public bool IsValid()
        {
            return receivers.Count > 0 && !isInProgress;
        }

        #endregion
    }
}