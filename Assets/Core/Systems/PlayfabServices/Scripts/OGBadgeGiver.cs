using Maintenance;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlayerServices
{
    public class OGBadgeGiver : MonoBehaviour
    {

        // Start is called before the first frame update
        void Start()
        {
            if (GameServiceManager.TryGetService(out PlayfabService service, OnServiceFound))
            {
                OnServiceFound(service);
            }
        }
        private void OnServiceFound(IService service)
        {
            if (service is PlayfabService playfabService)
            {
                Dictionary<string, string> map = new Dictionary<string, string>();
                map.Add(PlayfabGenericID.PLAYER_DATA_OG_BADGE_ID, true.ToString());

                playfabService.ClientUpdatePlayerData(map);
            }
        }
    }
}