using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LocationServices
{
    public class Location : MonoBehaviour
    {
        public LocationID id;

        private void Start()
        {
            if (GameServiceManager.TryGetService(out LocationFinderService service, OnServiceLocated))
            {
                OnServiceLocated(service);
            }
        }

        private void OnServiceLocated(IService service)
        {
            if (service is LocationFinderService locationService)
            {
                locationService.RegisterLocation(this);
            }
        }

        public Vector3 GetPosition()
        {
            return transform.position;
        }
    }

}