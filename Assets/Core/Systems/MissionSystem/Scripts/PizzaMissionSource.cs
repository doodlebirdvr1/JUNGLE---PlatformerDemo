using DeliverySystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MissionSystem
{
    public class PizzaMissionSource : MissionSource
    {
        public DeliveryService mission;

        public override bool CanProvideMission()
        {
            return mission != null && mission.IsValid();
        }

        public virtual void Start()
        {
            if (GameServiceManager.TryGetService(out DeliveryService service, OnServiceReceived))
            {
                OnServiceReceived(service);
            }
        }

        public void OnServiceReceived(IService service)
        {
            if (service is DeliveryService missionService)
            {
                mission = missionService;
            }
        }

    }
}