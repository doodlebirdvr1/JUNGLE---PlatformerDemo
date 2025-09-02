using System.Collections.Generic;
using UnityEngine;

namespace LocationServices
{
    public class LocationFinderService : MonoBehaviour, IService
    {
        private Dictionary<LocationID, Location> _locations = new Dictionary<LocationID, Location>();

        private void Start()
        {
            GameServiceManager.RegisterService(this);
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }

        public void RegisterLocation(Location location)
        {
            _locations.Add(location.id, location);
        }

        public bool TryGetLocation(LocationID locationID, out Location location)
        {
            if (_locations.TryGetValue(locationID, out location))
            {
                return true;
            }

            location = null;
            return false;
        }
    }
}